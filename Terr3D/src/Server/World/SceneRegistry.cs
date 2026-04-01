using Terr3D.Server.Components;
using Terr3D.Server.Entities;
using Terr3D.Utils;

namespace Terr3D.Server.World;

public class SceneRegistry
{
    public WorldSpawn Worldspawn {private set; get;}
    public Canvas Canvas {private set; get; }
    public readonly List<Component> components = [];
    public readonly List<Entity> entities = [];

    public readonly Dictionary<int, List<Renderer>> renderers = [];

    public readonly List<Renderer> canvasRenderers = [];


    public Camera CurrentCamera {get; set;}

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
        if (components.Contains(component))
        {
            Diagnostics.Warn($"Registering existing component for {component.Entity}");
            return;
        }
        components.Add(component);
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


    public void DestroyEntity(Entity entity)
    {
        entity.OnDestroyed();
        foreach(var c in entity.components)
        {
            if(c is Renderer r)
            {
                renderers[r.ShaderProgram].Remove(r);
            }
            c.OnDestroyed();
            components.Remove(c);
        }
        entity.components.Clear();
        foreach(var e in entity.children)
        {
            DestroyEntity(e.Entity);
        }
        entities.Remove(entity);
    }
}