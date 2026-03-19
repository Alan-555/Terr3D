using Terr3D.Server.Components;
using Terr3D.Server.Shared;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;

public abstract class Entity : IThinker
{
    public string Name { get; set; }
    public Scene Onstage {get;}
    public Transform Transform { get; set; }

    public List<Component> components = [];

    public IThinker Thinker => this;


    public Entity(Scene scene, string name)
    {
        Transform = AddComponent(new Transform());
        Name = name;
        Onstage = scene;
    }

    public T AddComponent<T>(T component) where T : Component
    {
        component.Bind(this);
        components.Add(component);
        Onstage.SceneRegistry.RegisterComponent(component);
        return component;
    }

    void IThinker.OnTransformUpdate()
    {
        foreach (var component in components)
            component.Thinker.OnTransformUpdate();
    }

}