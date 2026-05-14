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

    public Scene scene = scene;

    public SceneRegistry SceneRegistry { get; private set; } = scene.SceneRegistry;

    private DepthFrameBuffer depthFrameBuffer = new(1024);

    private Renderer? _debugDepthRenderer;

    /// <summary>
    /// Keeps track of the current frame we render. This is used not to render an object twice. Overflowing is fine, yet it may cause an object not to render for one frame under VERY specific conditions. Very unlikely
    /// </summary>
    uint _frame = 2; //start at 2 to avoid collisions with default renderedOn = 1

    Matrix4 _emptyMatrix = new();


    public List<Renderer> GetVisibleRenderers(ref Matrix4 viewProj)
    {
        //Gather all visible renderers
        List<Renderer> worldRenderers = [];

        //Static renderers
        worldRenderers.AddRange(scene.Partitioner.QueryFrustum(ref viewProj));

        // Add visible dynamic renderers (simple frustum check)
        foreach (var r in SceneRegistry.DynamicRenderers)
        {
            if (r.IsEnabled &&
             !r.IsDestroyed &&
             (
                r.rendererClass == RendererClass.RENDERER_PERSISTENT ||
                Volume_AABB.ClassifyVisibilityForFrustum(ref viewProj, r.DynamicAABB) != Visibility.NONE
             )
            )
            {
                worldRenderers.Add(r);
            }
        }

        return worldRenderers;
    }

    public void ShadowPass(Camera cam)
    {
        var sunDir = SceneRegistry.Worldspawn.SunDir;
        var lightSpaceMatrix = cam.ViewMatrix * cam.ProjectionMatrix;//GetLightSpaceMatrix(cam, sunDir);

        GL.Viewport(0, 0, depthFrameBuffer.res, depthFrameBuffer.res);
        GL.BindFramebuffer(FramebufferTarget.Framebuffer, depthFrameBuffer);
        GL.Clear(ClearBufferMask.DepthBufferBit);

        var worldRenderers = GetVisibleRenderers(ref lightSpaceMatrix);

        var shader = ResourceManager.Shaders[ResRegistry.Shaders.Depth];

        shader.SetUniform("lightSpaceMatrix", ref lightSpaceMatrix);

        foreach (var renderer in worldRenderers)
        {
            RenderShader(renderer, ref _emptyMatrix, ref _emptyMatrix, ref _emptyMatrix, shader);
        }


        //clean up
        GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
        GL.Viewport(0, 0, EngineWindow.Instance.ClientSize.X, EngineWindow.Instance.ClientSize.Y);

        _frame++;
    }


    public void RenderScene()
    {
        var cam = scene.SceneRegistry.CurrentCamera;

        //cache matrices
        var viewMatrix = cam.ViewMatrix;
        var projectionMatrix = cam.ProjectionMatrix;
        var orthoMatrix = cam.OrthoProjectionMatrix;
        var viewProj = viewMatrix * projectionMatrix;


        ShadowPass(cam);

        List<Renderer> worldRenderers;
        if (Player.debugCull)
        {
            var viewProjPlr = scene.SceneRegistry.PlayerCam.ViewMatrix * scene.SceneRegistry.PlayerCam.ProjectionMatrix;
            worldRenderers = GetVisibleRenderers(ref viewProjPlr);
        }
        else
            worldRenderers = GetVisibleRenderers(ref viewProj);

        if (_debugDepthRenderer == null)
        {
            var e = new EmptyEntity(scene, "ee", false);
            e.Transform.Position = (0,10,0);
            _debugDepthRenderer = e.AddRenderer(ResourceManager.Shaders[ResRegistry.Shaders.Shaded], ResourceManager.Meshes[ResRegistry.Meshes.Cube], RendererClass.RENDERER_PERSISTENT);
            _debugDepthRenderer.material = new ShadedMaterial()
            {
                albedo = new(depthFrameBuffer.depthTexture),
                diffuse = (1,1,1),
                specular = (0,0,0),
                shininess = 0
            };
        }

        // We render the debug renderer separately or ensure it's in the list
        // Since we grouped by shader, let's just add it to the list
        worldRenderers.Add(_debugDepthRenderer);


        //group renderers by their shader
        var groupedByShader = worldRenderers.GroupBy(r => r.ShaderProgram._resHandle);
        foreach (var group in groupedByShader)
        {
            var shader = group.First().ShaderProgram;
            shader.Use();
            foreach (var renderer in group)
            {
                RenderShader(renderer, ref viewMatrix, ref projectionMatrix, ref orthoMatrix);
            }
        }

        Profiler.Start(ProfilerPhase.FRAME_RENDER_UI);

        //render UI pass
        ResourceManager.Shaders[ResRegistry.Shaders.Font].Use();
        foreach (var fontRenderer in SceneRegistry.Canvas.FontRenderer.PrepareFrame())
        {
            RenderShader(fontRenderer, ref viewMatrix, ref projectionMatrix, ref orthoMatrix);
        }

        _frame++;
    }

    public void RenderShader(Renderer renderer, ref Matrix4 viewMatrix, ref Matrix4 projectionMatrix, ref Matrix4 orthoMatrix, ShaderProgram? shaderOverride = null)
    {
        //If the renderer is inactive, we do not draw it. Also, if it saw renderer already, we skip it as well
        if (!renderer.IsEnabled || renderer.IsDestroyed || renderer.renderedOn == _frame) return;

        renderer.renderedOn = _frame;

        var shader = shaderOverride ?? renderer.ShaderProgram;

        //Upload common uniforms to the GPU and set flags
        PrepareUniformsAndFlags(shader, renderer, ref viewMatrix, ref projectionMatrix, ref orthoMatrix, shaderOverride == null);

        //Bind the VAO
        GL.BindVertexArray(renderer.mesh.VAO);

        //Dispatch the draw call
        GL.DrawElements(PrimitiveType.Triangles, renderer.TriangleCount * 3, DrawElementsType.UnsignedInt, 0);

        //Unbind the VAO
        GL.BindVertexArray(0);

        //Clean up
        ClearFlagsAndUniforms(shader);
    }

    public void PrepareUniformsAndFlags(ShaderProgram shader, Renderer renderer, ref Matrix4 viewMatrix, ref Matrix4 projectionMatrix, ref Matrix4 orthoProjMatrix, bool doSetMaterials)
    {
        if (doSetMaterials && renderer.material != null)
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
        if (shader.behaviourFlags.HasFlag(CommonBehaviourFlags.USE_MODEL_ONLY))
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
    }


    public Matrix4 GetLightSpaceMatrix(Camera cam, Vector3 sunDir)
    {
        var invCamViewProj = cam.ViewMatrix * cam.ProjectionMatrix;
        invCamViewProj.Invert();

        Vector4[] NDC_Corners =
        [
            new(-1, -1, -1, 1), new(1, -1, -1, 1),
            new(-1,  1, -1, 1), new(1,  1, -1, 1),
            new(-1, -1,  1, 1), new(1, -1,  1, 1),
            new(-1,  1,  1, 1), new(1,  1,  1, 1)
        ];
        Vector3[] WorldPosCorners = new Vector3[8];
        Vector3 frustumCenter = new();

        for (int i = 0; i < 8; i++)
        {
            Vector4 worldPos = Vector4.TransformRow(NDC_Corners[i], invCamViewProj);
            WorldPosCorners[i] = new Vector3(worldPos.X / worldPos.W, worldPos.Y / worldPos.W, worldPos.Z / worldPos.W);
            frustumCenter += WorldPosCorners[i];
        }

        frustumCenter /= 8f;

        float distance = 100.0f;
        Vector3 lightCameraPos = frustumCenter - (sunDir * distance);

        // 2. Look from the new sky position down at the frustum center
        Matrix4 lightView = Matrix4.LookAt(lightCameraPos, frustumCenter, Vector3.UnitY);

        float minX = float.MaxValue, maxX = float.MinValue;
        float minY = float.MaxValue, maxY = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;

        // --- KEEP YOUR LIGHTSPACEPOS LOOP EXACTLY AS IT WAS ---
        for (int i = 0; i < 8; i++)
        {
            Vector4 lightSpacePos = Vector4.TransformRow(new Vector4(WorldPosCorners[i], 1.0f), lightView);
            minX = Math.Min(minX, lightSpacePos.X);
            maxX = Math.Max(maxX, lightSpacePos.X);
            minY = Math.Min(minY, lightSpacePos.Y);
            maxY = Math.Max(maxY, lightSpacePos.Y);
            minZ = Math.Min(minZ, lightSpacePos.Z);
            maxZ = Math.Max(maxZ, lightSpacePos.Z);
        }

        // 3. Calculate Near and Far planes.
        // Because OpenTK looks down the -Z axis, the Z coordinates are negative.
        // minZ is the furthest point (most negative), maxZ is the closest (least negative).
        float zNear = -maxZ;
        float zFar = -minZ;

        // 4. Add a little padding so geometry right on the edge doesn't flicker
        zNear -= 10.0f;
        zFar += 10.0f;

        Matrix4 lightProjection = Matrix4.CreateOrthographicOffCenter(minX, maxX, minY, maxY, zNear, zFar);
        return lightView * lightProjection;

    }

}