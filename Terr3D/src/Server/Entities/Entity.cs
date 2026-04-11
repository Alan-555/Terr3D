using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.Shared;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;

public abstract class Entity : IThinker
{
    public string Name { get; set; }
    public Scene Onstage { get; }
    public Transform Transform { get; private init; }

    public bool IsDestroyed { get; private set; }

    public List<Component> components = [];
    public readonly List<Transform> children = [];

    public IThinker Thinker => this;

    public bool IsEnabled => isEnabled;
    bool isEnabled = true;


    public Entity(Scene scene, string name)
    {
        Name = name;
        Onstage = scene;
        Transform = AddComponent<Transform>();
    }

    public T AddComponent<T>() where T : Component, new()
    {
        var component = new T();
        AddComponent(component);
        return component;
    }

    private void AddComponent(Component component)
    {
        component.Bind(this);
        components.Add(component);
        Onstage.SceneRegistry.RegisterComponent(component);
    }

    private void AddForeignComponent(Component component)
    {
        component.Bind(this);
        components.Add(component);
    }

    public Renderer AddRenderer(ShaderProgram shader, Mesh mesh, bool isStatic = false)
    {
        var renderer = new Renderer(shader, mesh);
        if (isStatic)
        {
            AddForeignComponent(renderer);
        }
        else
            AddComponent(renderer);
        return renderer;
    }

    void IThinker.OnTransformUpdate()
    {
        foreach (var component in components)
            component.Thinker.OnTransformUpdate();
    }

    public void SetEnabled(bool state)
    {
        isEnabled = state;
        if (state)
            OnEnable();
        else
            OnDisable();
        foreach (var component in components)
        {
            component.SetEnabled(state);
        }
        foreach (var child in children)
        {
            child.Entity.SetEnabled(isEnabled);
        }
    }



    public override string ToString() => $"{Name}[{GetType()}] @ {Transform}";

    public virtual void OnInitialise() { }

    public virtual void OnUpdate(float dt) { }

    public virtual void OnRender() { }

    public virtual void OnEnable() { }

    public virtual void OnDisable() { }

    public void Destroy()
    {
        IsDestroyed = true;
        Onstage.SceneRegistry.entities.Remove(this);
        OnDestroyed();
        foreach (var c in components)
        {
            if (c is Renderer r)
            {
                Onstage.SceneRegistry.renderers[r.ShaderProgram].Remove(r);
                Onstage.SceneRegistry.canvasRenderers.Remove(r);
            }
            c.Destroy();
        }
        components.Clear();
        foreach (var e in children)
        {
            e.Entity.Destroy();
        }
        if(Transform.Parent != null)
        {
            if(!Transform.Parent.Entity.IsDestroyed)
                Transform.Parent.Entity.children.Remove(Transform);
        }
    }
    public virtual void OnDestroyed() { }
}