using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;

namespace Terr3D.Server.World;

public class Scene
{
    public SceneRegistry SceneRegistry { get; private set; } = new();

    public void InitDebugScene()
    {
    }


    public void UpdateScene(float dt)
    {
        foreach (var ent in SceneRegistry.entities)
        {
            ent.OnUpdate(dt);
            foreach (var c in ent.components)
            {
                c.OnUpdate(dt);
            }
        }
    }

    public void RenderScene(float aspectRatio)
    {
        var allRenderers = SceneRegistry.components.OfType<CubeRenderer>();

        foreach (var renderer in allRenderers)
        {
            GL.UseProgram(renderer.ShaderProgramID);

            int modelLocation = GL.GetUniformLocation(renderer.ShaderProgramID, "model");
            int viewLocation = GL.GetUniformLocation(renderer.ShaderProgramID, "view");
            int projectionLocation = GL.GetUniformLocation(renderer.ShaderProgramID, "projection");

            var modelMatrix = renderer.Transform.ModelMatrix;
            var viewMatrix = SceneRegistry.CurrentCamera.ViewMatrix;
            var projectionMatrix = SceneRegistry.CurrentCamera.GetProjectionMatrix(aspectRatio);
            GL.UniformMatrix4(modelLocation, false, ref modelMatrix);
            GL.UniformMatrix4(viewLocation, false, ref viewMatrix);
            GL.UniformMatrix4(projectionLocation, false, ref projectionMatrix);

            GL.BindVertexArray(renderer.VaoID);
            GL.DrawArrays(PrimitiveType.Triangles, 0, 36);
            //GL.DrawArrays(PrimitiveType.Triangles, 0, renderer.VertexCount);
        }
    }

}