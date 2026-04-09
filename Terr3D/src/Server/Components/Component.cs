using Terr3D.Server.Shared;

namespace Terr3D.Server.Components;


/// <summary>
/// A base class for all components. Components provide general behaviour to be used across multiple Entities
/// </summary>
public abstract class Component : IThinker
{
    public IThinker Thinker => this;
    public Entities.Entity Entity { get; private set; }

    public bool IsDestroyed { get; private set; } = false;

    public Transform Transform => Entity.Transform;

    public bool HasPriorityUpdate = false;

    public bool IsEnabled => isEnabled;
    bool isEnabled = true;
    public void SetEnabled(bool state)
    {
        isEnabled = state;
        if (state)
            OnEnable();
        else
            OnDisable();
    }

    public void Bind(Entities.Entity entity)
    {
        Entity = entity;
    }

//TODO: unify destroy and enable functions into the thinker
    public void Destroy()
    {
        IsDestroyed = true;
        OnDestroyed();
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public virtual void OnInitialise() { }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public virtual void OnUpdate(float dt) { }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public virtual void OnEnable() { }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public virtual void OnDisable() { }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public virtual void OnDestroyed() { }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public virtual void OnTransformUpdate() { }

}
