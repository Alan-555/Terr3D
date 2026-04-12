using Terr3D.Server.Components;
using Terr3D.Server.Entities;
using Terr3D.Utils;

namespace Terr3D.Server.World;

/// <summary>
/// Used to register entities and other scene-wide accessible things. TODO: the registration system is a mess. Rework
/// </summary>
public class SceneRegistry
{
#pragma warning disable CS8618 //FIXME: the warning is there for a reason
    public WorldSpawn Worldspawn { private set; get; }
    public Canvas Canvas { private set; get; }


    /// <summary>
    /// All registered entities
    /// </summary>
    public readonly List<Entity> entities = [];

    /// <summary>
    /// All registered Renderers grouped by their common shader
    /// </summary>
    public readonly Dictionary<int, List<Renderer>> renderers = [];

    /// <summary>
    /// The current cam that renders
    /// </summary>
    public Camera CurrentCamera { get; set; } //TODO: unified cam registry + rendering to an arbitrary buffer rather than the screen directly to enable post processing. Only can be active at a time

    /// <summary>
    /// Mostly for debuging features and accessing the player... it's messy FIXME:
    /// </summary>
    public Camera PlayerCam { get; set; }
#pragma warning restore CS8618

    public void SetWorldSpawn(WorldSpawn worldspawn)
    {
        Worldspawn = worldspawn;
        RegisterEntity(worldspawn);
    }

    public void SetCanvas(Canvas canvas)
    {
        Canvas = canvas;
        RegisterEntity(canvas);
    }


    public void RegisterComponent(Component component)
    {
        //is it a renderer?
        if (component is Renderer renderer)
        {
            //try retrieving the list of common shaders
            var list = renderers.GetValueOrDefault(renderer.ShaderProgram);
            //if null, create a new one and add it to the dict
            if (list is null)
            {
                list = new();
                renderers[renderer.ShaderProgram] = list;
            }
            //add the renderer
            list.Add(renderer);
        }
    }

    public void RegisterEntity(Entity entity)
    {
        if (entities.Contains(entity))
        {
            Diagnostics.Warn($"Registering existing entity {entity}");
            return;
        }
        entities.Add(entity);
    }

}