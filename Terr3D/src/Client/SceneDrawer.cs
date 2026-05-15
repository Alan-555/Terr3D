using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.Entities;
using Terr3D.Server.Shared;
using Terr3D.Server.World;
using Terr3D.Utils;

namespace Terr3D.Client;

public class SceneDrawer
{

    const int DepthBufferRes = 1024;

    const float ShadowDistance = 32;

    public Scene scene;

    public SceneRegistry SceneRegistry { get; private set; }

    readonly DepthFrameBuffer depthBuffer = new(DepthBufferRes);

    Texture depthBufferTexture;

    public SceneDrawer(Scene scene)
    {
        this.scene = scene;
        SceneRegistry = scene.SceneRegistry;
        depthBufferTexture = new Texture(depthBuffer.depthMap);
    }

    /// <summary>
    /// Keeps track of the current frame we render. This is used not to render an object twice. Overflowing is fine, yet it may cause an object not to render for one frame under VERY specific conditions. Very unlikely
    /// </summary>
    uint _frame = 0;

    public Renderer debugDepth;

    public EmptyEntity debugCenter;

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

        var lightMatrix = DepthPass(ref viewMatrix, projectionMatrix);

        if (debugDepth == null)
        {
            var e = new EmptyEntity(scene, "", false);
            debugDepth = e.AddRenderer(ResourceManager.Shaders[ResRegistry.Shaders.ScreenTexture], ResourceManager.Meshes[ResRegistry.Meshes.Quad], RendererClass.RENDERER_UI);
            debugDepth.material = new ScreenTextureMaterial()
            {
                text = new(depthBuffer.depthMap),
            };

        }
        MatrixPackage mat = new(ref viewMatrix, ref projectionMatrix, ref viewProjMatrixForCulling, ref orthoMatrix, ref lightMatrix);

        RenderGeometry(ref mat);

        //render particles
        foreach (var ps in SceneRegistry.ParticleSystems)
        {
            ps.Render(ref mat.viewMatrix, ref mat.projectionMatrix);
        }

        //render UI pass
        ResourceManager.Shaders[ResRegistry.Shaders.Font].Use();
        foreach (var fontRenderer in SceneRegistry.Canvas.FontRenderer.PrepareFrame())
        {
            RenderShader(fontRenderer, ref mat, true, ResourceManager.Shaders[ResRegistry.Shaders.Font]);
        }

        _frame++;
    }

    Matrix4 DepthPass(ref Matrix4 viewMatrix, Matrix4 projectionMatrix)
    {
        projectionMatrix.M33 = -(ShadowDistance + Camera.Near) / (ShadowDistance - Camera.Near);
        projectionMatrix.M43 = -(2.0f * ShadowDistance * Camera.Near) / (ShadowDistance - Camera.Near);

        var viewProjMatrix = viewMatrix * projectionMatrix;
        var lightMatrix = CalculateLightMatrix(ref viewProjMatrix);
        GL.BindFramebuffer(FramebufferTarget.Framebuffer, (int)depthBuffer);
        GL.Viewport(0, 0, DepthBufferRes, DepthBufferRes);

        GL.Clear(ClearBufferMask.DepthBufferBit);

        var depthShader = ResourceManager.Shaders[ResRegistry.Shaders.Depth];

        depthShader.Use();

        depthShader.SetUniform("viewProjMatrix", ref lightMatrix);

        MatrixPackage mat = new(ref lightMatrix);
        RenderGeometry(ref mat, depthShader);

        GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
        GL.Viewport(0, 0, EngineWindow.Instance.ClientSize.X, EngineWindow.Instance.ClientSize.Y);

        _frame++;

        return lightMatrix;
    }

    void RenderGeometry(ref MatrixPackage mat, ShaderProgram? shaderOverride = null)
    {

        //Gather all visible renderers
        List<Renderer> worldRenderers = [];

        //Static renderers
        worldRenderers = scene.Partitioner.QueryFrustum(mat.viewProjMatrix);


        // Add visible dynamic renderers (simple frustum check)
        foreach (var r in SceneRegistry.DynamicRenderers)
        {
            if (r.IsEnabled &&
             !r.IsDestroyed &&
             (
                r.rendererClass == RendererClass.RENDERER_PERSISTENT ||
                Volume_AABB.ClassifyVisibilityForFrustum(mat.viewProjMatrix, r.DynamicAABB) != Visibility.NONE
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
                RenderShader(renderer, ref mat, false, shaderOverride);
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
                    RenderShader(renderer, ref mat, true, shader);
                }
            }
        }
    }

    void RenderShader(Renderer renderer, ref MatrixPackage mat, bool useMaterials, ShaderProgram shader)
    {
        //If the renderer is inactive, we do not draw it. Also, if it saw renderer already, we skip it as well
        if (!renderer.IsEnabled || renderer.IsDestroyed || renderer.renderedOn == _frame) return;

        renderer.renderedOn = _frame;

        //Upload common uniforms to the GPU and set flags
        PrepareUniformsAndFlags(shader, renderer, ref mat, useMaterials);

        //Bind the VAO
        GL.BindVertexArray(renderer.mesh.VAO);

        //Dispatch the draw call
        GL.DrawElements(PrimitiveType.Triangles, renderer.TriangleCount * 3, DrawElementsType.UnsignedInt, 0);

        //Unbind the VAO
        GL.BindVertexArray(0);

        //Clean up
        ClearFlagsAndUniforms(shader);
    }

    void PrepareUniformsAndFlags(ShaderProgram shader, Renderer renderer, ref MatrixPackage mat, bool useMaterials)
    {
        if (useMaterials && renderer.material != null)
        {
            renderer.ApplyMaterial();
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.TRANSFORM_TO_NDC))
        {
            var modelMatrix = renderer.Transform.GlobalMatrix;
            shader.SetUniform("model", ref modelMatrix);
            shader.SetUniform("view", ref mat.viewMatrix);
            shader.SetUniform("projection", ref mat.projectionMatrix);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_MODEL_MATRIX))
        {
            var modelMatrix = renderer.Transform.GlobalMatrix;
            shader.SetUniform("model", ref modelMatrix);
        }
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_INV_PROJ_VIEW))
        {
            var invProjView = (new Matrix4(new Matrix3(mat.viewMatrix)) * mat.projectionMatrix).Inverted();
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
            shader.SetUniform("projection", ref mat.orthoMatrix);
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
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_SHADOW_MAP))
        {
            shader.SetUniform("shadowMap", ref depthBufferTexture, 31);
            shader.SetUniform("lightMatrix", ref mat.lightMatrix);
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

    public Matrix4 CalculateLightMatrix(ref Matrix4 viewProjMatrix)
    {
        var ivpMat = viewProjMatrix.Inverted();

        Vector3[] corners = [
            new(-1, -1, -1),
            new(+1, -1, -1),
            new(-1, +1, -1),
            new(+1, +1, -1),

            new(-1, -1, +1),
            new(+1, -1, +1),
            new(-1, +1, +1),
            new(+1, +1, +1),
        ];

        Vector3[] corners_world = new Vector3[8];

        Vector3 center = default;

        for (int i = 0; i < 8; i++)
        {
            var v4 = new Vector4(corners[i], 1) * ivpMat;
            corners_world[i] = v4.Xyz / v4.W;

            center += corners_world[i];
        }

        center /= 8;

        var lightPos = center + (scene.SceneRegistry.Worldspawn.SunDir * 32f);
        Quaternion inverseSunRot = scene.SceneRegistry.Worldspawn.Sun.Transform.Rotation.Inverted();

        Matrix4 lightRotationMatrix = Matrix4.CreateFromQuaternion(inverseSunRot);

        Matrix4 lightTranslationMatrix = Matrix4.CreateTranslation(-lightPos);

        var lightViewMatrix = lightTranslationMatrix * lightRotationMatrix;

        Vector3 minPoint = new Vector3(float.PositiveInfinity);
        Vector3 maxPoint = new Vector3(float.NegativeInfinity);

        for (int i = 0; i < 8; i++)
        {
            var v4 = new Vector4(corners_world[i], 1) * lightViewMatrix;
            var lightSpacePos = v4.Xyz;

            minPoint = Vector3.ComponentMin(minPoint, lightSpacePos);
            maxPoint = Vector3.ComponentMax(maxPoint, lightSpacePos);
        }

        float worldUnitsPerTexel = (maxPoint.X - minPoint.X) / DepthBufferRes;

        minPoint.X = MathF.Floor(minPoint.X / worldUnitsPerTexel) * worldUnitsPerTexel;
        maxPoint.X = MathF.Floor(maxPoint.X / worldUnitsPerTexel) * worldUnitsPerTexel;
        minPoint.Y = MathF.Floor(minPoint.Y / worldUnitsPerTexel) * worldUnitsPerTexel;
        maxPoint.Y = MathF.Floor(maxPoint.Y / worldUnitsPerTexel) * worldUnitsPerTexel;

        float zMultiplier = 25.0f;
        float zNear = -maxPoint.Z - zMultiplier;
        float zFar = -minPoint.Z + zMultiplier;

        var lightProjectionMatrix = Matrix4.CreateOrthographicOffCenter(
            minPoint.X, maxPoint.X,
            minPoint.Y, maxPoint.Y,
            zNear, zFar
        );

        return lightViewMatrix * lightProjectionMatrix;

    }

}


readonly ref struct MatrixPackage
{
    public readonly ref Matrix4 viewMatrix;
    public readonly ref Matrix4 projectionMatrix;
    public readonly ref Matrix4 viewProjMatrix;
    public readonly ref Matrix4 orthoMatrix;
    public readonly ref Matrix4 lightMatrix;

    public MatrixPackage(
        ref Matrix4 viewMatrix,
        ref Matrix4 projectionMatrix,
        ref Matrix4 viewProjMatrix,
        ref Matrix4 orthoMatrix,
        ref Matrix4 lightMatrix)
    {
        this.viewMatrix = ref viewMatrix;
        this.projectionMatrix = ref projectionMatrix;
        this.viewProjMatrix = ref viewProjMatrix;
        this.orthoMatrix = ref orthoMatrix;
        this.lightMatrix = ref lightMatrix;
    }

    public MatrixPackage(ref Matrix4 viewProjMatrix)
    {
        this.viewProjMatrix = ref viewProjMatrix;
    }
}