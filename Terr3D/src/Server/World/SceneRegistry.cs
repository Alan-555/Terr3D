using Terr3D.Server.Components;
using Terr3D.Server.Entities;
using Terr3D.Utils;

namespace Terr3D.Server.World;

public class SceneRegistry
{
    public WorldSpawn Worldspawn {private set; get;}
    public Canvas Canvas {private set; get; }
    public readonly List<Entity> entities = [];

    public readonly Dictionary<int, List<Renderer>> renderers = [];

    public readonly List<Renderer> canvasRenderers = [];

    public Camera CurrentCamera {get; set;} //TODO: unified cam registry. Only can be active at a time

    public Camera PlayerCam {get; set;}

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
        if(component is Renderer renderer)
        {
            //try retrieving the list of common shaders
            var list = renderers.GetValueOrDefault(renderer.ShaderProgram);
            //if null, create a new one and add it to the dict
            if(list is null)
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
            Diagnostics.Warn($"Registering existing component for {entity}");
            return;
        }
        entities.Add(entity);
    }

}