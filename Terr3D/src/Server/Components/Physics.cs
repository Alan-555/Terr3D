using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Terr3D.Client;
using Terr3D.Client.Resources;

namespace Terr3D.Server.Components;

public class Physics : Component
{

    public static readonly Vector3 Gravity = new(0, -9.81f, 0);

    public float Drag = 0.5f;
    public float Friction = 5.0f;

    public bool entityFalls = true;

    public bool IsGrounded => Entity.Onstage.SceneRegistry.Worldspawn.SampleHeight(Transform.LocalPosition) >= Transform.LocalPosition.Y;


    public Vector3 Velocity => velocity;
    Vector3 velocity = new();

    public void Push(Vector3 pushVector)
    {
        velocity += pushVector;
    }

    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);
        DebugControls(dt);
        float groundHeight = Entity.Onstage.SceneRegistry.Worldspawn.SampleHeight(Transform.LocalPosition);

        if (entityFalls)
            velocity += Gravity * dt;
        else
            Transform.LocalPosition = new(Transform.LocalPosition.X, groundHeight, Transform.LocalPosition.Z);


        velocity -= velocity * Drag * dt;

        if (IsGrounded)
        {
            ApplyFriction(dt);
        }


        Transform.LocalPosition += velocity * dt;


        if (Transform.LocalPosition.Y < groundHeight)
        {
            Transform.LocalPosition = new Vector3(Transform.LocalPosition.X, groundHeight, Transform.LocalPosition.Z);
            velocity.Y = 0;
        }
    }

    private void ApplyFriction(float dt)
    {
        Vector3 horizontalVel = new Vector3(velocity.X, 0, velocity.Z);
        float speed = horizontalVel.Length;

        if (speed > 0)
        {
            float drop = Friction * dt;
            float newSpeed = Math.Max(0, speed - drop);

            velocity.X *= (newSpeed / speed);
            velocity.Z *= (newSpeed / speed);
        }
    }

    private void DebugControls(float dt)
    {
        Vector3 move = new();
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.Left)) move.X = -1; ;
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.Right)) move.X = 1;
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.Up)) move.Z = -1;
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.Down)) move.Z = 1;

        velocity += move * dt * 7;
    }


}