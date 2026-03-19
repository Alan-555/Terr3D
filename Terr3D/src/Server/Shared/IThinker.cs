namespace Terr3D.Server.Shared;

public interface IThinker
{
    //Start
    public virtual void OnInitialise(){}


    //Loop
    public virtual void OnUpdate(double dt){}
    public virtual void OnRender(){}

    //Change state
    public virtual void OnEnable(){}
    public virtual void OnDisable(){}

    //Events
    public virtual void OnTransformUpdate(){}

    //End
    public virtual void OnDestroyed(){}
}