using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;

/// <summary>
/// Represent a physical entity in the world
/// </summary>
public class ModelEntity : Entity
{
    public Renderer Renderer {get; private set;}
    public ModelEntity(Scene scene, string name, ShaderProgram shader, Mesh mesh, bool isStatic = false) : base(scene, name, isStatic)
    {
        Renderer = AddRenderer(shader, mesh, isStatic ? RendererClass.RENDERER_STATIC : RendererClass.RENDERER_DYNAMIC);
    }

    public ModelEntity(Scene scene, ModelDefinition definition) : base(scene, $"{definition.Name}", definition.Properties.IsStatic) //TODO: names
    {
        
    }

    public void ComputeStaticBB()
    {
        Renderer.ComputeStaticBB();
        /*var e = new ModelEntity(Onstage, "", Renderer.ShaderProgram,ResourceManager.Meshes.cube);
        Onstage.SceneRegistry.RegisterEntity(e);
        e.Transform.Position = Renderer.staticBoundingBox.Position;
        e.Transform.Scale = Renderer.staticBoundingBox.HalfExtents * 2;*/
    }
}