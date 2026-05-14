using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.Entities;
using Terr3D.Server.Shared;
using Terr3D.Server.World;
using Terr3D.Utils;

namespace Terr3D.Client;

public class SceneDrawer(Scene scene)
{

    const int DepthBufferRes = 1024;

    public Scene scene = scene;

    public SceneRegistry SceneRegistry { get; private set; } = scene.SceneRegistry;

    readonly DepthFrameBuffer depthBuffer = new(DepthBufferRes);

    /// <summary>
    /// Keeps track of the current frame we render. This is used not to render an object twice. Overflowing is fine, yet it may cause an object not to render for one frame under VERY specific conditions. Very unlikely
    /// </summary>
    uint _frame = 0;

    public Renderer debugDepth;

    public void RenderScene()
    {
        var cam = SceneRegistry.CurrentCamera;

        //cache matrices
        var viewMatrix = cam.ViewMatrix;
        var projectionMatrix = cam.ProjectionMatrix;
        var orthoMatrix = cam.OrthoProjectionMatrix;
        var viewProjMatrixForCulling = viewMatrix * projectionMatrix;

        if (Player.debugCull)
            viewProjMatrixForCulling = SceneRegistry.PlayerCam.ViewMatrix * SceneRegistry.PlayerCam.ProjectionMatrix;
        
        DepthPass(ref viewProjMatrixForCulling);

        if(debugDepth == null)
        {
            var e = new EmptyEntity(scene, "", false);
            debugDepth = e.AddRenderer(ResourceManager.Shaders[ResRegistry.Shaders.ScreenTexture], ResourceManager.Meshes[ResRegistry.Meshes.Quad], RendererClass.RENDERER_PERSISTENT);
            debugDepth.material = new ScreenTextureMaterial()
            {
                text = new(depthBuffer.depthMap),
            };

        }

        RenderGeometry(ref viewMatrix, ref projectionMatrix, ref orthoMatrix, ref viewProjMatrixForCulling);


        //render UI pass
        ResourceManager.Shaders[ResRegistry.Shaders.Font].Use();
        foreach (var fontRenderer in SceneRegistry.Canvas.FontRenderer.PrepareFrame())
        {
            RenderShader(fontRenderer, ref viewMatrix, ref projectionMatrix, ref orthoMatrix, true, ResourceManager.Shaders[ResRegistry.Shaders.Font]);
        }

        _frame++;
    }

    void DepthPass(ref Matrix4 viewProjMatrix)
    {
        GL.BindFramebuffer(FramebufferTarget.Framebuffer, (int)depthBuffer);
        GL.Viewport(0, 0, DepthBufferRes, DepthBufferRes);

        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        var depthShader = ResourceManager.Shaders[ResRegistry.Shaders.Depth];

        depthShader.Use();

        depthShader.SetUniform("viewProjMatrix", ref viewProjMatrix);

        var identity = Matrix4.Identity;
        RenderGeometry(ref identity, ref identity, ref identity, ref viewProjMatrix, depthShader);

        GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
        GL.Viewport(0, 0, EngineWindow.Instance.ClientSize.X, EngineWindow.Instance.ClientSize.Y);

        _frame++;
    }

    void RenderGeometry(ref Matrix4 viewMatrix, ref Matrix4 projectionMatrix, ref Matrix4 orthoMatrix, ref Matrix4 viewProjMatrixForCulling, ShaderProgram? shaderOverride = null)
    {

        //Gather all visible renderers
        List<Renderer> worldRenderers = [];

        //Static renderers
        worldRenderers = scene.Partitioner.QueryFrustum(viewProjMatrixForCulling);


        // Add visible dynamic renderers (simple frustum check)
        foreach (var r in SceneRegistry.DynamicRenderers)
        {
            if (r.IsEnabled &&
             !r.IsDestroyed &&
             (
                r.rendererClass == RendererClass.RENDERER_PERSISTENT ||
                Volume_AABB.ClassifyVisibilityForFrustum(viewProjMatrixForCulling, r.DynamicAABB) != Visibility.NONE
             )
            )
            {
                worldRenderers.Add(r);
            }
        }

        if (shaderOverride != null)
        {
            shaderOverride.Use();
            foreach (var renderer in worldRenderers)
            {
                RenderShader(renderer, ref viewMatrix, ref projectionMatrix, ref orthoMatrix, false, shaderOverride);
            }
        }
        else
        {
            //group renderers by their shader
            var groupedByShader = worldRenderers.GroupBy(r => r.ShaderProgram._resHandle);
            foreach (var group in groupedByShader)
            {
                var shader = group.First().ShaderProgram;
                shader.Use();
                foreach (var renderer in group)
                {
                    RenderShader(renderer, ref viewMatrix, ref projectionMatrix, ref orthoMatrix, true, shader);
                }
            }
        }
    }

    public void RenderShader(Renderer renderer, ref Matrix4 viewMatrix, ref Matrix4 projectionMatrix, ref Matrix4 orthoMatrix, bool useMaterials, ShaderProgram shader)
    {
        //If the renderer is inactive, we do not draw it. Also, if it saw renderer already, we skip it as well
        if (!renderer.IsEnabled || renderer.IsDestroyed || renderer.renderedOn == _frame) return;

        renderer.renderedOn = _frame;

        //Upload common uniforms to the GPU and set flags
        PrepareUniformsAndFlags(shader, renderer, ref viewMatrix, ref projectionMatrix, ref orthoMatrix, useMaterials);

        //Bind the VAO
        GL.BindVertexArray(renderer.mesh.VAO);

        //Dispatch the draw call
        GL.DrawElements(PrimitiveType.Triangles, renderer.TriangleCount * 3, DrawElementsType.UnsignedInt, 0);

        //Unbind the VAO
        GL.BindVertexArray(0);

        //Clean up
        ClearFlagsAndUniforms(shader);
    }

    public void PrepareUniformsAndFlags(ShaderProgram shader, Renderer renderer, ref Matrix4 viewMatrix, ref Matrix4 projectionMatrix, ref Matrix4 orthoProjMatrix, bool useMaterials)
    {
        if (useMaterials && renderer.material != null)
        {
            renderer.ApplyMaterial();
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.TRANSFORM_TO_NDC))
        {
            var modelMatrix = renderer.Transform.GlobalMatrix;
            shader.SetUniform("model", ref modelMatrix);
            shader.SetUniform("view", ref viewMatrix);
            shader.SetUniform("projection", ref projectionMatrix);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_MODEL_MATRIX))
        {
            var modelMatrix = renderer.Transform.GlobalMatrix;
            shader.SetUniform("model", ref modelMatrix);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_INV_PROJ_VIEW))
        {
            var invProjView = (new Matrix4(new Matrix3(viewMatrix)) * projectionMatrix).Inverted();
            shader.SetUniform("invProjView", ref invProjView);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_SKY))
        {
            GL.Disable(EnableCap.CullFace);
            GL.DepthFunc(DepthFunction.Lequal);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_SUN_DIR))
        {
            Vector3 sunDir = SceneRegistry.Worldspawn.SunDir;
            shader.SetUniform("sunDir", ref sunDir);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_CAMERA_POS))
        {
            Vector3 camPos = SceneRegistry.CurrentCamera.Transform.Position;
            shader.SetUniform("camPos", ref camPos);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_ALPHA_BLEND))
        {
            GL.Disable(EnableCap.CullFace);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
            GL.Enable(EnableCap.Blend);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_ORTHO_PROJ))
        {
            GL.Disable(EnableCap.CullFace);
            shader.SetUniform("projection", ref orthoProjMatrix);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_DYNAMIC_LIGHTS))
        {
            var camPos = new Vector4(SceneRegistry.CurrentCamera.Transform.Position, 1f);
            shader.SetUniform("plrLight.pos", ref camPos);
            var clr = new Vector3(245, 186, 69) / 255f;
            shader.SetUniform("plrLight.colour", ref clr);
            float intensity = 2;
            shader.SetUniform("plrLight.intensity", ref intensity);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_WIREFRAME))
        {
            GL.PolygonMode(MaterialFace.FrontAndBack, PolygonMode.Line);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_RENDER_PRIORITY))
        {
            GL.Disable(EnableCap.CullFace);
            GL.DepthFunc(DepthFunction.Always);
        }
    }

    public void ClearFlagsAndUniforms(ShaderProgram shader)
    {
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_SKY))
        {
            GL.Enable(EnableCap.CullFace);
            GL.DepthFunc(DepthFunction.Less);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_ALPHA_BLEND))
        {
            GL.Enable(EnableCap.CullFace);
            GL.Disable(EnableCap.Blend);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_ORTHO_PROJ))
        {
            GL.Enable(EnableCap.CullFace);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_WIREFRAME))
        {
            GL.PolygonMode(MaterialFace.FrontAndBack, PolygonMode.Fill);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_RENDER_PRIORITY))
        {
            GL.Enable(EnableCap.CullFace);
            GL.DepthFunc(DepthFunction.Less);
        }
    }

}