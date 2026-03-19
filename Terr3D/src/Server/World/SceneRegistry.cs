using Terr3D.Server.Components;
using Terr3D.Server.Entities;
using Terr3D.Utils;

namespace Terr3D.Server.World;

public class SceneRegistry
{
    readonly List<Component> components = [];
    readonly List<Entity> entities = [];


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
        
    }
}