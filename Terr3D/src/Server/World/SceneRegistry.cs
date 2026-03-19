using Terr3D.Server.Components;
using Terr3D.Server.Entities;
using Terr3D.Utils;

namespace Terr3D.Server.World;

public class SceneRegistry
{
    public readonly List<Component> components = [];
    public readonly List<Entity> entities = [];

    public Camera CurrentCamera {get; set;}


    public void RegisterComponent(Component component)
    {
        if (components.Contains(component))
        {
            Diagnostics.Warn($"Registering existing component for {component.Entity}");
            return;
        }
        components.Add(component);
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