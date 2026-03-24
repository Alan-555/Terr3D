using Terr3D.Server.Components;
using Terr3D.Server.Entities;
using Terr3D.Utils;

namespace Terr3D.Server.World;

public class SceneRegistry
{
    public WorldSpawn Worldspawn {private set; get;}
    public readonly List<Component> components = [];
    public readonly List<Entity> entities = [];

    public readonly Dictionary<int, List<Renderer>> renderers = new();

    public Camera CurrentCamera {get; set;}

    public void SetWorldSpawn(WorldSpawn worldspawn)
    {
        Worldspawn = worldspawn;
        RegisterEntity(worldspawn);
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
            var list = renderers.GetValueOrDefault(renderer.ShaderProgramID);
            //if null, create a new one and add it to the dict
            if(list is null)
            {
                list = new();
                renderers[renderer.ShaderProgramID] = list;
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