namespace Terr3D.Server.Components;

public abstract class Component : Shared.IThinker
{
    public Shared.IThinker Thinker => this;
    public Entities.Entity Entity {get; private set;}

    public Transform Transform => Entity.Transform;

    public void Bind(Entities.Entity entity)
    {
        Entity = entity;
    }
}
