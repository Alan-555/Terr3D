using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Terr3D.Client;
using Terr3D.Client.Resources;
using Terr3D.Utils;

namespace Terr3D.Server.Components;

public class Physics : Component
{

    public static readonly Vector3 Gravity = new(0, -9.81f, 0);

    public float Drag = 0.5f;
    public float Friction = 5.0f;

    public bool entityFalls = true;

    public bool IsGrounded => MathF.Abs(Transform.Position.Y - Entity.Onstage.SceneRegistry.Worldspawn.SampleHeight(Transform.Position)) < 0.5f;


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
        float groundHeight = Entity.Onstage.SceneRegistry.Worldspawn.SampleHeight(Transform.Position);

        if (entityFalls)
            velocity += Gravity * dt;
        else
            Transform.Position = new(Transform.Position.X, groundHeight, Transform.Position.Z);


        velocity -= velocity * Drag * dt;

        if (IsGrounded)
        {
            var normal = Entity.Onstage.SceneRegistry.Worldspawn.GetTerrainNormal(Transform.Position);
            float steepness = Vector3.Dot(Vector3.UnitY, normal);
            ApplyFriction(dt, steepness);
            ApplySlopeForce(dt, steepness, normal);
        }

        Transform.Position += velocity * dt;


        if (Transform.Position.Y < groundHeight)
        {
            Transform.Position = new Vector3(Transform.Position.X, groundHeight, Transform.Position.Z);
            velocity.Y = 0;
        }
        var worldExtents = Entity.Onstage.SceneRegistry.Worldspawn.TerrainSize / 2f - 0.1f;
        if (Math.Abs(Transform.Position.X) >= worldExtents || Math.Abs(Transform.Position.Z) >= worldExtents)
        {
            Transform.Position = new Vector3(
                Math.Clamp(Transform.Position.X, -worldExtents, worldExtents),
                Transform.Position.Y,
                Math.Clamp(Transform.Position.Z, -worldExtents, worldExtents)
            );
        }
    }

    private void ApplySlopeForce(float dt, float steepness, Vector3 normal)
    {
        if (steepness > 0.5f)
            return;
        normal.Y = -normal.Y;
        Push(normal * dt * 1000);
    }

    private void ApplyFriction(float dt, float steepness)
    {
        Vector3 horizontalVel = new Vector3(velocity.X, 0, velocity.Z);
        float speed = horizontalVel.Length;

        if (speed > 0)
        {
            steepness = MathF.Min(steepness / 20, 1);
            float drop = Friction * dt * (check ? steepness : 1);
            float newSpeed = Math.Max(0, speed - drop);

            velocity.X *= (newSpeed / speed);
            velocity.Z *= (newSpeed / speed);
        }
    }
    bool check = false;
    private void DebugControls(float dt)
    {
        Vector3 move = new();
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.LeftShift))
        {
            if (Screen.Instance.KeyboardState.IsKeyDown(Keys.Left)) move.X = -1; ;
            if (Screen.Instance.KeyboardState.IsKeyDown(Keys.Right)) move.X = 1;
            if (Screen.Instance.KeyboardState.IsKeyDown(Keys.Up)) move.Z = -1;
            if (Screen.Instance.KeyboardState.IsKeyDown(Keys.Down)) move.Z = 1;
        }
        if (Screen.Instance.KeyboardState.IsKeyPressed(Keys.F))
        {
            check = !check;
            Diagnostics.Debug("Steepness check now "+check);
        }

        velocity += move * dt * 10;
    }


}