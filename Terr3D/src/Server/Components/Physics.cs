using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Terr3D.Client;
using Terr3D.Client.Resources;
using Terr3D.Server.Entities;
using Terr3D.Utils;

namespace Terr3D.Server.Components;

public class Physics : Component
{

    public static readonly Vector3 Gravity = new(0, -9.81f, 0);

    public float Drag = 0.5f;
    public float Friction = 5.0f;

    public float SlopePushForce = 200f;

    public float SlopeLimit = MathHelper.DegreesToRadians(45);

    public bool entityFalls = true;

    public bool IsGrounded => MathF.Abs(Transform.Position.Y - Entity.Onstage.SceneRegistry.Worldspawn.SampleHeight(Transform.Position)) < 0.5f;


    public Vector3 Velocity => _velocity;
    Vector3 _velocity = new();

    public void Push(Vector3 pushVector)
    {
        _velocity += pushVector;
    }

    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);
        DebugControls(dt);
        float groundHeight = Entity.Onstage.SceneRegistry.Worldspawn.SampleHeight(Transform.Position);

        if (entityFalls)
            _velocity += Gravity * dt;
        else
            Transform.Position = new(Transform.Position.X, groundHeight, Transform.Position.Z);


        _velocity -= _velocity * Drag * dt;

        var normal = Entity.Onstage.SceneRegistry.Worldspawn.GetTerrainNormal(Transform.Position);
        float steepness = Vector3.Dot(Vector3.UnitY, normal);
        if (IsGrounded)
        {
            ApplyFriction(dt, steepness);
            //ApplySlopeForce(dt, steepness, normal);
        }
        
        if(Vector3.CalculateAngle(Vector3.UnitY, normal) > SlopeLimit && IsGrounded)
        {
            float force = (1 - steepness) * 10;
            _velocity.X += (1f - normal.Y) * normal.X * SlopePushForce * dt * force;
            _velocity.Z += (1f - normal.Y) * normal.Z * SlopePushForce * dt * force;
        }
        
        Entity.Onstage.SceneRegistry.Canvas.RenderLabel($"{IsGrounded}", 5);

        Transform.Position += _velocity * dt;


        if (Transform.Position.Y < groundHeight)
        {
            Transform.Position = new Vector3(Transform.Position.X, groundHeight, Transform.Position.Z);
            _velocity.Y = 0;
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

    private void ApplyFriction(float dt, float steepness)
    {
        Vector3 horizontalVel = new Vector3(_velocity.X, 0, _velocity.Z);
        float speed = horizontalVel.Length;

        if (speed > 0)
        {
            steepness = MathF.Min(steepness / 20, 1);
            float drop = Friction * dt * (check ? steepness : 1);
            float newSpeed = Math.Max(0, speed - drop);

            _velocity.X *= (newSpeed / speed);
            _velocity.Z *= (newSpeed / speed);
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
            Diagnostics.Debug("Steepness check now " + check);
        }

        _velocity += move * dt * 10;
    }


}