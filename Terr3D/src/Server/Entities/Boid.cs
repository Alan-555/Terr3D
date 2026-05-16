using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.Shared;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;


public class Boid : Entity
{
    Renderer renderer;
    BoidManager manager;

    Boid[] otherVisibleBoids;

    Vector3 velocity;


    float maxSpeed = 12;
    float minSpeed = 3;

    float safeRadius = 5f;
    float sensoryRadius = 15f;

    float separationStrength = 1f;
    float alignmentStrength = 0.01f;
    float cohesionStrength = 0.07f;

    float turnFactor = 0.2f;

    float avoidanceStrength = 5f;
    float avoidanceLookahead = 10f;

    public Boid(Scene scene, string name, BoidManager boidManager) : base(scene, name, false)
    {
        this.manager = boidManager;
        renderer = AddComponent(new Renderer(ResourceManager.Shaders[ResRegistry.Shaders.Shaded], ResourceManager.Meshes[ResRegistry.Meshes.Cube]));
    }
    public override void OnUpdate(float dt)
    {
        otherVisibleBoids = [.. YieldOtherVisibleBoids(safeRadius)];
        velocity += Separation() * separationStrength;
        otherVisibleBoids = [.. YieldOtherVisibleBoids(sensoryRadius)];
        velocity += Alignment() * alignmentStrength;
        velocity += Cohesion() * cohesionStrength;

        velocity += AvoidObstacles() * avoidanceStrength;

        StayWithinBounds();

        float speed = velocity.Length;

        if (speed < 0.0001f)
        {
            velocity = new Vector3(1, 0, 0) * minSpeed;
        }
        else
        {
            if (speed > maxSpeed)
            {
                velocity = velocity / speed * maxSpeed;
            }
            if (speed < minSpeed)
            {
                velocity = velocity / speed * minSpeed;
            }
        }

        Transform.Position += velocity * dt;
    }



    IEnumerable<Boid> YieldOtherVisibleBoids(float dst)
    {
        foreach (var other in manager.Boids)
        {
            if (other == this || Vector3.Distance(Transform.Position, other.Transform.Position) > dst) continue;
            yield return other;
        }
        yield break;
    }

    Vector3 Separation()
    {
        Vector3 sepVector = default;
        foreach (var other in otherVisibleBoids)
        {
            Vector3 away = Transform.Position - other.Transform.Position;
            if (away.LengthSquared > 0.0001f)
            {
                away.Normalize();
                sepVector += away;
            }
            else
            {
                sepVector += new Vector3(0.01f, 0, 0.01f);
            }
        }
        if (otherVisibleBoids.Length == 0) return default;
        sepVector /= otherVisibleBoids.Length;
        return sepVector;

    }

    Vector3 Alignment()
    {
        Vector3 neighbourhoodVelocity = default;
        foreach (var other in otherVisibleBoids)
        {
            neighbourhoodVelocity += other.velocity;
        }

        if (otherVisibleBoids.Length == 0) return default;
        neighbourhoodVelocity /= otherVisibleBoids.Length;

        return neighbourhoodVelocity - velocity;
    }

    Vector3 Cohesion()
    {
        Vector3 avgPos = default;
        foreach (var other in otherVisibleBoids)
        {
            avgPos += other.Transform.Position;
        }
        if (otherVisibleBoids.Length == 0) return default;
        avgPos /= otherVisibleBoids.Length;

        return avgPos - Transform.Position;

    }

    Vector3 AvoidObstacles()
    {
        if (velocity.LengthSquared < 0.001f) return default;

        Ray forwardRay = new Ray(Transform.Position, velocity);
        if (Onstage.Partitioner.Raycast(forwardRay, out var hit))
        {
            if (hit.Distance < avoidanceLookahead)
            {
                float forceFactor = 1.0f - (hit.Distance / avoidanceLookahead);
                return hit.Normal * forceFactor;
            }
        }

        return default;
    }

    void StayWithinBounds()
    {
        var halfSize = Onstage.SceneRegistry.Worldspawn.TerrainSize / 2f;
        if (Transform.Position.X < -halfSize)
            velocity.X += turnFactor;
        if (Transform.Position.X > halfSize)
            velocity.X -= turnFactor;
        if (Transform.Position.Z < -halfSize)
            velocity.Z += turnFactor;
        if (Transform.Position.Z > halfSize)
            velocity.Z -= turnFactor;

        if (Transform.Position.Y < Onstage.SceneRegistry.Worldspawn.SampleHeight(Transform.Position))
            velocity.Y += turnFactor * 5;
        if (Transform.Position.Y > Onstage.SceneRegistry.Worldspawn.TerrainHeight * 1)
            velocity.Y -= turnFactor;
    }
}