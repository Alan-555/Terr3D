using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.Shared;
using Terr3D.Server.World;
using Terr3D.Utils;

namespace Terr3D.Server.Entities;


public class Boid : Entity
{
    Renderer renderer;
    BoidManager manager;

    Vector3 velocity;


    float maxSpeed = 10;
    float minSpeed = 3;

    float safeRadius = 10f;
    float sensoryRadius = 15f;

    float separationStrength = 3.2f;
    float alignmentStrength = 0.08f;
    float cohesionStrength = 0.3f;

    float turnFactor = 3f;

    float avoidanceStrength = 25f;
    float avoidanceLookahead = 10f;

    public bool IsSafe {get; private set;}

    // Rescue state
    public bool IsRescued { get; set; } = false;
    public Vector3 RescueCenter { get; set; }
    private float _rescueTimer = 0f;
    private const float RescueMaxHeight = 200f;
    private const float RescueSpiralRadius = 5f;
    private const float RescueAscentSpeed = 20f;
    private const float RescueSpiralSpeed = 3f;

    public Boid(Scene scene, string name, BoidManager boidManager) : base(scene, name, false)
    {
        this.manager = boidManager;
        renderer = AddComponent(new Renderer(ResourceManager.Shaders[ResRegistry.Shaders.Shaded], ResourceManager.Meshes[ResRegistry.Meshes.Dragon]));
        renderer.material = new ShadedMaterial()
        {
            albedo = ResourceManager.Textures[ResRegistry.Textures.EmptyWhite],
            diffuse = GetVibrant(),
            specular = new(0.1f),
            shininess = 10
        };
    }
    public void UpdateBoid(float dt, (Vector3 Position, float Strength, float radius)[] attractions)
    {
        if (IsRescued)
        {
            UpdateRescueSpiral(dt);
            return;
        }

        Hurt(dt);

        var (proximityBoids, closeByBoids) = GetOtherBoids();
        Vector3 separationForce = Separation(proximityBoids) * separationStrength;

        Vector3 alignmentForce = Alignment(closeByBoids) * alignmentStrength;
        Vector3 cohesionForce = Cohesion(closeByBoids) * cohesionStrength;

        Vector3 avoidanceForce = AvoidObstacles() * avoidanceStrength;
        Vector3 boundsForce = GetBoundsSteeringForce();
        Vector3 attractionForce = CalculateAttractionForce(attractions);

        Vector3 totalSteering = separationForce + alignmentForce + cohesionForce + avoidanceForce + boundsForce + attractionForce;

        velocity += totalSteering * dt * 20f;

        if (velocity.LengthSquared > 0.001f)
        {
            float targetSpeed = maxSpeed;
            Vector3 wishDir = velocity.Normalized();
            
            //how well do we move towards the desired dir
            float alignmentWithTarget = Vector3.Dot(Transform.Forward, wishDir);
            
            //slow down if we want to turn and we're way to quick
            float speedMultiplier = MathHelper.Clamp(0.7f + 0.3f * alignmentWithTarget, 0.4f, 1.0f);
            float adjustedTargetSpeed = targetSpeed * speedMultiplier;

            //ensure the smooth acceleration
            float newSpeed = MathHelper.Lerp(velocity.Length, adjustedTargetSpeed, dt * 2f);
            newSpeed = MathHelper.Clamp(newSpeed, minSpeed, maxSpeed);
            
            velocity = wishDir * newSpeed;
        }
        else
        {
            velocity = Transform.Forward * minSpeed;
        }

        float speed = velocity.Length;

        //look towards the velocity
        if (velocity.LengthSquared > 0.001f)
        {
            Matrix4 lookAt = Matrix4.LookAt(Vector3.Zero, velocity, Vector3.UnitY);
            Quaternion targetRotation = lookAt.Inverted().ExtractRotation();
            
            Transform.Rotation = Quaternion.Slerp(Transform.Rotation, targetRotation, turnFactor * dt * 50f);
        }

        Transform.Position += Transform.Forward * speed * dt;

        velocity = Transform.Forward * speed;
    }

    float damage;
    const float criticalDamage = 5f;

    private void Hurt(float dt)
    {
        if(IsSafe || !Onstage.SceneRegistry.Gameplay.ShouldBeDamaged(Transform.Position, true)) return;

        damage += dt;

        if(damage >= criticalDamage)
        {
            Diagnostics.Debug($"Boid {this} died :("); //TODO: make them fall to the ground, tho that's gonna be very sad :(
            manager.BoidDeath();
            Destroy();
        }
    }

    public override void OnDestroyed()
    {
        base.OnDestroyed();
        manager.RemoveBoid(this);

    }

    private void UpdateRescueSpiral(float dt)
    {
        _rescueTimer += dt * RescueSpiralSpeed;
        
        //calculate spiral pos
        float angle = _rescueTimer;
        float radius = RescueSpiralRadius;
        
        Vector3 targetPos = new Vector3(
            RescueCenter.X + MathF.Cos(angle) * radius,
            Transform.Position.Y + Math.Max(1,Transform.Position.Y * Transform.Position.Y) * RescueAscentSpeed * dt,
            RescueCenter.Z + MathF.Sin(angle) * radius
        );

        Vector3 desiredDir = (targetPos - Transform.Position);
        if (desiredDir.LengthSquared > 0.001f)
        {
            desiredDir.Normalize();
            
            Matrix4 lookAt = Matrix4.LookAt(Vector3.Zero, desiredDir, Vector3.UnitY);
            Quaternion targetRotation = lookAt.Inverted().ExtractRotation();
            Transform.Rotation = Quaternion.Slerp(Transform.Rotation, targetRotation, dt * 5f);
        }

        //move forward
        float speed = RescueAscentSpeed;
        Transform.Position += Transform.Forward * speed * dt;
        velocity = Transform.Forward * speed;

        if (Transform.Position.Y > RescueMaxHeight)
        {
            manager.RescueBoid();
            Destroy();
        }
    }

    Vector3 GetBoundsSteeringForce()
    {
        Vector3 force = default;
        var halfSize = Onstage.SceneRegistry.Worldspawn.TerrainSize / 2f;
        if (Transform.Position.X < -halfSize)
            force.X += turnFactor;
        if (Transform.Position.X > halfSize)
            force.X -= turnFactor;
        if (Transform.Position.Z < -halfSize)
            force.Z += turnFactor;
        if (Transform.Position.Z > halfSize)
            force.Z -= turnFactor;

        float groundHeight = Onstage.SceneRegistry.Worldspawn.SampleHeight(Transform.Position);
        if (Transform.Position.Y < groundHeight + 3f)
            force.Y += turnFactor * 2;
        if (Transform.Position.Y > Onstage.SceneRegistry.Worldspawn.TerrainHeight * 1.5f)
            force.Y -= turnFactor;

        return force;
    }



    (List<Boid> proximity, List<Boid> close) GetOtherBoids()
    {
        List<Boid> proximity = [], close = [];
        foreach (var other in manager.Boids)
        {
            if (other == this) continue;
            float distance = Vector3.Distance(Transform.Position, other.Transform.Position);

            //if the other boid is in the safe radius we add it to both lists immediately
            if(distance <= safeRadius)
            {
                proximity.Add(other);
                close.Add(other);
            }
            //perhaps its only in the sensory radius
            else if(distance <= sensoryRadius)
                close.Add(other);
        }
        return (proximity, close);
    }

    Vector3 Separation(List<Boid> relevantBoids)
    {
        Vector3 sepVector = default;
        foreach (var other in relevantBoids)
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
        if (relevantBoids.Count == 0) return default;
        sepVector /= relevantBoids.Count;
        return sepVector;

    }

    Vector3 Alignment(List<Boid> relevantBoids)
    {
        Vector3 neighbourhoodVelocity = default;
        foreach (var other in relevantBoids)
        {
            neighbourhoodVelocity += other.velocity;
        }

        if (relevantBoids.Count == 0) return default;
        neighbourhoodVelocity /= relevantBoids.Count;

        return neighbourhoodVelocity - velocity;
    }

    Vector3 Cohesion(List<Boid> relevantBoids)
    {
        Vector3 avgPos = default;
        foreach (var other in relevantBoids)
        {
            avgPos += other.Transform.Position;
        }
        if (relevantBoids.Count == 0) return default;
        avgPos /= relevantBoids.Count;

        return avgPos - Transform.Position;

    }

    Vector3 CalculateAttractionForce((Vector3 Position, float Strength, float radius)[] attractions)
    {
        Vector3 force = default;
        bool isSafe = false;
        foreach (var att in attractions)
        {
            Vector3 toTarget = att.Position - Transform.Position;
            float dist = MathF.Max(toTarget.Length - att.radius, 0);
            if (dist > 0.001f)
            {
                float weight = 1.0f;
                if (dist > 10f)
                {
                    weight = MathF.Exp(-(dist - 10f) * 0.5f);
                }
                else if(att.Strength >= 9.5f)
                {
                    isSafe = true;
                }
                
                force += (toTarget / dist) * att.Strength * weight;

            }
        }
        IsSafe = isSafe;
        return force;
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

    public static Vector3 GetVibrant()
    {
        float high = 1.0f;
        float low = (float)(Random.Shared.NextDouble() * 0.2);
        float mid = (float)Random.Shared.NextDouble();

        return Random.Shared.Next(6) switch
        {
            0 => new (high, mid,  low),
            1 => new (high, low,  mid),
            2 => new (mid,  high, low),
            3 => new (low,  high, mid),
            4 => new (mid,  low,  high),
            _ => new (low,  mid,  high)
        };
    }
}