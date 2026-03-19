namespace Terr3D.Server.Shared;

public interface IThinker
{
    //Start
    void OnInitialise();


    //Loop
    void OnUpdate(float dt);
    void OnRender();

    //Change state
    void OnEnable();
    void OnDisable();

    //Events
    void OnTransformUpdate();

    //End
    void OnDestroyed();
}