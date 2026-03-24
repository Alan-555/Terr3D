using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.Entities;
using Terr3D.Utils;

namespace Terr3D.Server.World;

public class Scene
{
    public SceneRegistry SceneRegistry { get; private set; } = new();

    public void InitWorld()
    {
        Diagnostics.Info("Initialising world...");
        WorldSpawn worldSpawn = new(this, "worldspawn", "res/textures/terrain.bmp");
        SceneRegistry.SetWorldSpawn(worldSpawn);
        Diagnostics.Info("Scene init done");
    }

    public void InitDebugScene()
    {
        Diagnostics.Info("Spawning debug entities...");
        Player player = new Player(this, "Player");
        SceneRegistry.RegisterEntity(player);

        SceneRegistry.CurrentCamera = player.playerCamera;

        DebugEntity dragon = new(this, "dragon", ResourceManager.Meshes.majesticDragon);
        dragon.Transform.Position = new Vector3(0, 0, -1);
        SceneRegistry.RegisterEntity(dragon);
        dragon.AddComponent<Physics>();

        DebugEntity tea = new(this, "tea", ResourceManager.Meshes.tea, false);
        tea.Transform.Position = new Vector3(5, 0, 0);
        tea.Transform.Rotation = Quaternion.FromEulerAngles(0, -90, 0);
        SceneRegistry.RegisterEntity(tea);
        tea.Transform.SetParent(dragon.Transform);

        for (int i = 0; i < 100; i++)
        {
            DebugEntity bb = new(this, "Bambang", ResourceManager.Meshes.bambang);
            bb.Transform.Position = new Vector3(Random.Shared.Next(0, 16), 100, Random.Shared.Next(0, 16));
            SceneRegistry.RegisterEntity(bb);
            bb.AddComponent<Physics>();
        }
    }


    public void UpdateScene(float dt)
    {
        foreach (var ent in SceneRegistry.entities)
        {
            if (!ent.IsEnabled)
                continue;
            ent.OnUpdate(dt);
            foreach (var c in ent.components)
            {
                if (!c.IsEnabled)
                    continue;
                c.OnUpdate(dt);
            }
        }
    }

    public void RenderScene(float aspectRatio)
    {
        var allRenderers = SceneRegistry.components.OfType<Renderer>();

        foreach (var renderer in allRenderers)
        {
            if (!renderer.IsEnabled) continue;
            GL.UseProgram(renderer.ShaderProgramID);

            int modelLocation = GL.GetUniformLocation(renderer.ShaderProgramID, "model");
            int viewLocation = GL.GetUniformLocation(renderer.ShaderProgramID, "view");
            int projectionLocation = GL.GetUniformLocation(renderer.ShaderProgramID, "projection");

            var modelMatrix = renderer.Transform.GlobalMatrix;
            var viewMatrix = SceneRegistry.CurrentCamera.ViewMatrix;
            var projectionMatrix = SceneRegistry.CurrentCamera.GetProjectionMatrix(aspectRatio);
            GL.UniformMatrix4(modelLocation, false, ref modelMatrix);
            GL.UniformMatrix4(viewLocation, false, ref viewMatrix);
            GL.UniformMatrix4(projectionLocation, false, ref projectionMatrix);

            GL.BindVertexArray(renderer.mesh.VAO);

            GL.DrawElements(PrimitiveType.Triangles, renderer.TriangleCount * 3, DrawElementsType.UnsignedInt, 0);

            GL.BindVertexArray(0);
        }

        var shaderInvokers = SceneRegistry.components.OfType<ShaderInvoker>();
        foreach (var shaderInvoker in shaderInvokers)
        {
            if (!shaderInvoker.IsEnabled || shaderInvoker.GetType() != typeof(ShaderInvoker)) continue;
            GL.UseProgram(shaderInvoker.ShaderProgramID);
            //GL.DepthFunc(DepthFunction.Lequal);
            var viewMatrix = SceneRegistry.CurrentCamera.ViewMatrix;
            var projectionMatrix = SceneRegistry.CurrentCamera.GetProjectionMatrix(aspectRatio);

            Matrix4 invProjView = (viewMatrix * projectionMatrix).Inverted();
            var sun = new Vector3(MathF.PI, 0, 0);

            int invProjViewLoc = GL.GetUniformLocation(shaderInvoker.ShaderProgramID, "invProjView");
            int sunDirLoc = GL.GetUniformLocation(shaderInvoker.ShaderProgramID, "sunDir");
            GL.UniformMatrix4(invProjViewLoc, false, ref invProjView);
            GL.Uniform3(sunDirLoc, ref sun);
            GL.DrawArrays(PrimitiveType.Triangles, 0, 3);
            //GL.DepthFunc(DepthFunction.Less);
        }
    }

}