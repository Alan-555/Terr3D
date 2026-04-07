using OpenTK.Mathematics;
using Terr3D.Server.Shared;

namespace Terr3D.Server.Components;

public abstract class Component : IThinker
{
    public IThinker Thinker => this;
    public Entities.Entity Entity { get; private set; }

    public bool IsDestroyed {get; private set;} = false;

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

    public virtual void OnInitialise() { }

    public virtual void OnUpdate(float dt) { }

    public virtual void OnRender() { }

    public virtual void OnEnable() { }

    public virtual void OnDisable() { }

    public void Destroy()
    {
        IsDestroyed = true;
        OnDestroyed();
    }
    public virtual void OnDestroyed() { }

    public virtual void OnTransformUpdate() { }

}
