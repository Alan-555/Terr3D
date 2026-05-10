using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.Shared;
using Terr3D.Server.World;
using Terr3D.Utils;

namespace Terr3D.Server.Entities;

/// <summary>
/// An entity that can exist in the word. Implements its own custom logic and borrows behaviour from attached components
/// </summary>
public abstract class Entity : IThinker, IUpdates
{
    public string Name { get; set; }

    /// <summary>
    /// The scene this entity is on
    /// </summary>
    public Scene Onstage { get; }

    /// <summary>
    /// The transformation of this entity
    /// </summary>
    public Transform Transform { get; private init; }

    /// <summary>
    /// Whether this entity has been destroyed
    /// </summary>
    public bool IsDestroyed { get; private set; }

    /// <summary>
    /// Whether this entity is static
    /// </summary>
    public bool IsStatic {get; private set; }

    /// <summary>
    /// List of all attached components
    /// </summary>
    public List<Component> components = [];

    /// <summary>
    /// List of its children
    /// </summary>
    public readonly List<Transform> children = [];

    public IThinker Thinker => this;

    public bool IsEnabled => isEnabled;
    bool isEnabled = true;


    public Entity(Scene scene, string name, bool isStatic)
    {
        IsStatic = isStatic;
        Name = name;
        Onstage = scene;
        Transform = AddComponent<Transform>();
        
        // Automatic registration
        Onstage.SceneRegistry.RegisterEntity(this);
    }

    /// <summary>
    /// Attaches a new component to this entity
    /// </summary>
    /// <typeparam name="T">The classname of the component to instantiate and attach</typeparam>
    /// <returns>The instantiated and attached entity</returns>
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

    /// <summary>
    /// Adds a new renderer with the specified params
    /// </summary>
    /// <param name="shader">The shader program to use</param>
    /// <param name="mesh">The mesh to render</param>
    /// <param name="isStatic">Whether it is a static renderer subject to culling</param>
    /// <returns>Returns the instantiated and attached renderer</returns>
    public Renderer AddRenderer(ShaderProgram shader, Mesh mesh, RendererClass rendererClass = RendererClass.RENDERER_DYNAMIC)
    {
        if(IsStatic && rendererClass == RendererClass.RENDERER_DYNAMIC)
            Diagnostics.Warn("Creating a dynamic renderer on a static object!");
        if(!IsStatic && rendererClass == RendererClass.RENDERER_STATIC)
            Diagnostics.Error("Creating a static renderer on a dynamic object!");            
        var renderer = new Renderer(shader, mesh, rendererClass);
        AddComponent(renderer);
        return renderer;
    }

    /// <summary>
    /// Adds a new BoxCollider with the specified params
    /// </summary>
    /// <returns>Returns the instantiated and attached BoxCollider</returns>
    public BoxCollider AddBoxCollider(Vector3 halfExtents, Vector3 centerOffset, bool isStatic = false)
    {
        var collider = new BoxCollider(halfExtents, centerOffset, isStatic);
        AddComponent(collider);
        return collider;
    }

    public AABB_Collider AddAABB_Collider(Vector3 halfExtents, Vector3 centerOffset, bool isStatic = false)
    {
        var collider = new AABB_Collider(halfExtents, centerOffset, isStatic);
        AddComponent(collider);
        return collider;
    }

    void IThinker.OnTransformUpdate()
    {
        if(IsStatic) return;
        foreach (var component in components)
            component.Thinker.OnTransformUpdate();
        foreach(var child in children)
            child.Entity.Thinker.OnTransformUpdate();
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
        Onstage.SceneRegistry.UnregisterEntity(this);
        OnDestroyed();
        foreach (var c in components)
        {
            c.Destroy();
        }
        components.Clear();
        foreach (var e in children)
        {
            e.Entity.Destroy();
        }
        if (Transform.Parent != null)
        {
            if (!Transform.Parent.Entity.IsDestroyed)
                Transform.Parent.Entity.children.Remove(Transform);
        }
    }
    public virtual void OnDestroyed() { }
}