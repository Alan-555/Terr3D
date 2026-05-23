using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.Shared;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;


public class CloudHazard : Entity, ISupportsWireframe
{
    public readonly float _radius = 0;
    RainParticleSystem _rain;

    float speed = 1f;

    Vector3 velocity;

    Vector3 wanderDir;

    float patience;

    float worldExtents;

    public CloudHazard(Scene scene, string name, float radius) : base(scene, name, false)
    {
        _radius = radius;
        _rain = AddComponent(new RainParticleSystem(5000, radius));
        _rain.intensity = 1;
        worldExtents = Onstage.SceneRegistry.Worldspawn.TerrainSize / 2f - 0.1f;
        scene.SceneRegistry.Worldspawn.boidManager.AttractionPoints.Add(new(() => Transform.Position, -50f, _radius));

        AddComponent(new WireframeBoxRenderer(this, WireframeBoxRenderer.ColourCloudPoison, false));

    }

    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);
        patience -= dt;

        if (Math.Abs(Transform.Position.X) >= worldExtents || Math.Abs(Transform.Position.Z) >= worldExtents)
        {
            Transform.Position = new Vector3(
                Math.Clamp(Transform.Position.X, -worldExtents, worldExtents),
                Transform.Position.Y,
                Math.Clamp(Transform.Position.Z, -worldExtents, worldExtents)
            );

            wanderDir = (Vector3.Zero - Transform.Position).Normalized();
            patience = 20f;
        }

        if (patience <= 0)
        {
            NewWanderDir();
            patience = Random.Shared.NextSingle() * 50f + 10f;
        }
        Move(dt);
    }

    void Move(float dt)
    {
        Accelerate(wanderDir, speed, dt);
        Transform.Position += velocity * dt;
        Transform.Position = Transform.Position with { Y = 30 };
    }
    //TODO: same code in Player, unify
    void Accelerate(Vector3 wishDir, float wishSpeed, float dt)
    {
        //check how much the wishDir matches current velocity
        float actualWishDirSize = Vector3.Dot(velocity, wishDir);

        float speedToAdd = wishSpeed - actualWishDirSize;

        if (speedToAdd <= 0) return;

        //calculate the acceleration speed based on how much speed remain until a cap is reached
        float accelSpeed = MathF.Min(5f * dt * wishSpeed, speedToAdd);

        //actually accelerate
        velocity += new Vector3(wishDir.X * accelSpeed, 0, wishDir.Z * accelSpeed);
    }

    void NewWanderDir()
    {
        float angle = Random.Shared.NextSingle() * MathF.Tau;
        wanderDir = new Vector3(MathF.Cos(angle), 0, MathF.Sin(angle));
    }

    public Vector3 GetPos()
    {
        return Transform.Position;
    }

    public Quaternion GetRot()
    {
        return Quaternion.Identity;
    }

    public Vector3 GetScale()
    {
        return new Vector3(_radius);
    }
}