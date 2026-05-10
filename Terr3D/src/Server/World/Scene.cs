using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Terr3D.Client;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.Entities;
using Terr3D.Server.Shared;
using Terr3D.Utils;

namespace Terr3D.Server.World;

public class Scene
{
    public SceneRegistry SceneRegistry { get; private set; } = new();

    public SpacePartitioner Partitioner { get; private set; }

    /// <summary>
    /// Keeps track of the current frame we render. This is used not to render an object twice. Overflowing is fine, yet it may cause an object not to render for one frame under VERY specific conditions. Very unlikely
    /// </summary>
    uint _frame = 0;

    /// <summary>
    /// Initialises the world
    /// </summary>
    public void InitWorld()
    {
        Diagnostics.Info("Initialising world...");
        WorldSpawn worldSpawn = new(this, "worldspawn", "res/textures/skala.png");

        //Prepare the space partitioner
        Diagnostics.Info("Generating partitioning data...");
        Partitioner = new(worldSpawn);

        //Spawn canvas
        Canvas canvas = new(this, "Canvas");
        SceneRegistry.SetCanvas(canvas);

        //Spawn player
        Player player = new Player(this, "Player");

        SceneRegistry.CurrentCamera = player.playerCamera;

        Diagnostics.Info("Scene init done");
    }

    public void InitDebugScene()
    {
        Diagnostics.Info("Spawning debug entities...");


        /*DebugEntity dragon = new(this, "dragon", ResourceManager.Meshes.majesticDragon);
        dragon.Transform.Position = new Vector3(0, 0, -1);
        //dragon.AddComponent<Physics>();

        DebugEntity tea = new(this, "tea", ResourceManager.Meshes.tea, false);
        tea.Transform.Position = new Vector3(5, 0, 0);
        tea.Transform.Rotation = Quaternion.FromEulerAngles(0, -90, 0);
        tea.Transform.SetParent(dragon.Transform);

        for (int i = 0; i < 100; i++)
        {
            DebugEntity bb = new(this, "Bambang", ResourceManager.Meshes.bambang);
            bb.Transform.Position = new Vector3(Random.Shared.Next(0, 16), 100, Random.Shared.Next(0, 16));
            bb.AddComponent<Physics>();
        }*/
    }

    /// <summary>
    /// Updates all enabled entities and their components
    /// </summary>
    /// <param name="dt">The deltatime</param>
    public void UpdateScene(float dt)
    {
        //iterate all updatable objects
        foreach (var updatable in SceneRegistry.UpdatableObjects)
        {
            //check if the subject is enabled
            if (updatable is Entity { IsEnabled: false }) continue;
            if (updatable is Component { IsEnabled: false }) continue;

            updatable.OnUpdate(dt);
        }
    }

    public void RenderScene()
    {
        //cache matrices
        var viewMatrix = SceneRegistry.CurrentCamera.ViewMatrix;
        var projectionMatrix = SceneRegistry.CurrentCamera.ProjectionMatrix;
        var orthoMatrix = SceneRegistry.CurrentCamera.OrthoProjectionMatrix;

        //Gather all visible renderers
        List<Renderer> worldRenderers = [];

        var cam = Player.debugCull ? SceneRegistry.PlayerCam : SceneRegistry.CurrentCamera;

        Profiler.Start(ProfilerPhase.FRAME_RESOLVE_STATIC);

        //Static renderers
        worldRenderers.AddRange(Partitioner.QueryFrustum(cam));

        Profiler.Start(ProfilerPhase.FRAME_RESOLVE_DYNAMIC);

        // Add visible dynamic renderers (simple frustum check)
        foreach (var r in SceneRegistry.DynamicRenderers)
        {
            if (r.IsEnabled &&
             !r.IsDestroyed &&
             (
                r.rendererClass == RendererClass.RENDERER_PERSISTENT ||
                Volume_AABB.ClassifyVisibilityForFrustum(cam, r.DynamicAABB) != Visibility.NONE
             )
            )
            {
                worldRenderers.Add(r);
            }
        }

        Profiler.Start(ProfilerPhase.FRAME_RENDER);
        Profiler.Start(ProfilerPhase.FRAME_RENDER_GEOMETRY);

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
        ResourceManager.Shaders[Resources.Shaders.Font].Use();
        foreach (var fontRenderer in SceneRegistry.Canvas.FontRenderer.PrepareFrame())
        {
            RenderShader(fontRenderer, ref viewMatrix, ref projectionMatrix, ref orthoMatrix);
        }

        _frame++;
    }

    public void RenderShader(Renderer renderer, ref Matrix4 viewMatrix, ref Matrix4 projectionMatrix, ref Matrix4 orthoMatrix)
    {
        //If the renderer is inactive, we do not draw it. Also, if it saw renderer already, we skip it as well
        if (!renderer.IsEnabled || renderer.IsDestroyed || renderer.renderedOn == _frame) return;

        renderer.renderedOn = _frame;

        var shader = renderer.ShaderProgram;

        //Upload common uniforms to the GPU and set flags
        PrepareUniformsAndFlags(shader, renderer, ref viewMatrix, ref projectionMatrix, ref orthoMatrix);

        //Bind the VAO
        GL.BindVertexArray(renderer.mesh.VAO);

        //Dispatch the draw call
        GL.DrawElements(PrimitiveType.Triangles, renderer.TriangleCount * 3, DrawElementsType.UnsignedInt, 0);

        //Unbind the VAO
        GL.BindVertexArray(0);

        //Clean up
        ClearFlagsAndUniforms(shader);
    }

    public void PrepareUniformsAndFlags(ShaderProgram shader, Renderer renderer, ref Matrix4 viewMatrix, ref Matrix4 projectionMatrix, ref Matrix4 orthoProjMatrix)
    {
        if (renderer.material != null)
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


    public void DestroyScene()
    {
        Entity[] tempE = new Entity[SceneRegistry.Entities.Count];
        SceneRegistry.Entities.CopyTo(tempE);
        foreach (var ent in tempE)
        {
            ent.Destroy();
        }

    }
}