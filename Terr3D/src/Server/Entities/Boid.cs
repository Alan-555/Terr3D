using OpenTK.Mathematics;
using Terr3D.Client;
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

    public bool IsSafe { get; private set; }

    Vector3 _docileTarget;
    Vector3? _docileRestingPlace;

    const float DefaultSafetyThreshold = 2f;
    float _safetyThreshold = DefaultSafetyThreshold;

    public BoidState State => _state;

    BoidState _state = BoidState.Normal_AI;

    BoidConfig cfg = new();

    float damage;
    float criticalDamage;

    //Rescue
    public Vector3 RescueCenter { get; set; }
    private float _rescueTimer = 0f;
    const float RescueMaxHeight = 200f;
    const float RescueSpiralRadius = 5f;
    const float RescueAscentSpeed = 20f;
    const float RescueSpiralSpeed = 3f;

    public Boid(Scene scene, string name, BoidManager boidManager) : base(scene, name, false)
    {
        this.manager = boidManager;
        renderer = AddComponent(new Renderer(ResourceManager.Shaders[ResourceIndex.Shaders.Shaded], ResourceManager.Meshes[ResourceIndex.Meshes.Dragon]));
        renderer.material = new ShadedMaterial()
        {
            albedo = ResourceManager.Textures[ResourceIndex.Textures.EmptyWhite],
            diffuse = GetVibrant(),
            specular = new(0.1f),
            shininess = 10
        };

        criticalDamage = Random.Shared.NextSingle() * 10 + 10f; //TODO: engine random class
    }
    Physics? _deadPhysics;

    public override void OnUpdate(float dt)
    {
        if (_state == BoidState.Dead)
        {
            if (_deadPhysics == null)
            {
                //this is quite sad :(
                _deadPhysics = AddComponent(new Physics());
                _deadPhysics.Push(velocity);
            }
            else
            {
                if (Transform.Position.Y - Onstage.Globals.Worldspawn.SampleHeight(Transform.Position) < 0.01f)
                {

                    _deadPhysics.Destroy();
                }
            }
        }
    }

    public void UpdateBoid(float dt, (Vector3 Position, float Strength, float radius)[] attractions)
    {
        if (_state == BoidState.Dead) return;
        if (_state == BoidState.Rescued)
        {
            UpdateRescue(dt);
            return;
        }
        else if (_state == BoidState.Docile)
        {
            CalculateAttractionForce(attractions);
            UpdateDocile(dt);
        }
        else //normal AI
        {
            UpdateNormal(dt, attractions);
        }


        if (_state == BoidState.Dead) return;

        if (IsSafe)
        {
            if (Vector3.Distance(Transform.Position, _docileTarget) < _safetyThreshold)
            {
                _state = BoidState.Docile;
            }
            _safetyThreshold -= 0.01f * dt;
        }
        else
        {
            _docileRestingPlace = null;
            _safetyThreshold = DefaultSafetyThreshold;
            _state = BoidState.Normal_AI;
        }
    }


    private void UpdateNormal(float dt, (Vector3 Position, float Strength, float radius)[] attractions)
    {
        Hurt(dt);

        var (proximityBoids, closeByBoids) = GetOtherBoids();
        Vector3 separationForce = Separation(proximityBoids) * cfg.separationStrength;

        Vector3 alignmentForce = Alignment(closeByBoids) * cfg.alignmentStrength;
        Vector3 cohesionForce = Cohesion(closeByBoids) * cfg.cohesionStrength;

        Vector3 avoidanceForce = AvoidObstacles() * cfg.avoidanceStrength;
        Vector3 boundsForce = GetBoundsSteeringForce();
        Vector3 attractionForce = CalculateAttractionForce(attractions);

        Vector3 totalSteering = separationForce + alignmentForce + cohesionForce + avoidanceForce + boundsForce + attractionForce;

        velocity += totalSteering * dt * 20f;

        Fly(dt);
    }

    private void Fly(float dt)
    {
        if (velocity.LengthSquared > 0.001f)
        {
            float targetSpeed = cfg.maxSpeed;
            Vector3 wishDir = velocity.Normalized();

            //how well do we move towards the desired dir
            float alignmentWithTarget = Vector3.Dot(Transform.Forward, wishDir);

            //slow down if we want to turn and we're way to quick
            float speedMultiplier = MathHelper.Clamp(0.7f + 0.3f * alignmentWithTarget, 0.4f, 1.0f);
            float adjustedTargetSpeed = targetSpeed * speedMultiplier;

            //ensure the smooth acceleration
            float newSpeed = MathHelper.Lerp(velocity.Length, adjustedTargetSpeed, dt * 2f);
            newSpeed = MathHelper.Clamp(newSpeed, cfg.minSpeed, cfg.maxSpeed);

            velocity = wishDir * newSpeed;
        }
        else
        {
            velocity = Transform.Forward * cfg.minSpeed;
        }

        float speed = velocity.Length;

        //look towards the velocity
        if (velocity.LengthSquared > 0.001f)
        {
            Matrix4 lookAt = Matrix4.LookAt(Vector3.Zero, velocity, Vector3.UnitY);
            Quaternion targetRotation = lookAt.Inverted().ExtractRotation();

            Transform.Rotation = Quaternion.Slerp(Transform.Rotation, targetRotation, cfg.turnFactor * dt * 50f);
        }

        Transform.Position += Transform.Forward * speed * dt;

        velocity = Transform.Forward * speed;
    }

    private void Hurt(float dt)
    {
        if (IsSafe || !Onstage.Globals.Gameplay.ShouldBeDamaged(Transform.Position, true)) return;

        damage += dt;

        if (damage >= criticalDamage)
        {
            Diagnostics.Debug($"Boid {this} died :("); //TODO: make them fall to the ground, tho that's gonna be very sad :(
            manager.BoidDeath();
            manager.RemoveBoid(this);
            _state = BoidState.Dead;
        }
    }

    private void UpdateRescue(float dt)
    {
        _rescueTimer += dt * RescueSpiralSpeed;

        //calculate spiral pos
        float angle = _rescueTimer;
        float radius = RescueSpiralRadius;

        Vector3 targetPos = new Vector3(
            RescueCenter.X + MathF.Cos(angle) * radius,
            Transform.Position.Y + Math.Max(1, Transform.Position.Y * Transform.Position.Y) * RescueAscentSpeed * dt,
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

    float _jumpCooldown;
    bool _settled = false;
    float _settledY = 0;
    float _velY = 0f;
    Quaternion _targetRotation;

    private void UpdateDocile(float dt)
    {
        float ground = Onstage.Globals.Worldspawn.SampleHeight(Transform.Position);
        if (_docileRestingPlace == null)
        {
            _docileRestingPlace = RandHelper.RandomPointInUnitCircle3D(1f) + _docileTarget with { Y = Onstage.Globals.Worldspawn.SampleHeight(_docileTarget) };
            _settled = false;
        }

        if (!_settled)
        {
            if (Vector3.Distance(_docileRestingPlace.Value, Transform.Position) > 0.05f)
            {
                Transform.Position = Transform.Position.MoveTowards(_docileRestingPlace.Value, 2f, dt);

                Vector3 dir = (_docileRestingPlace.Value - Transform.Position);
                if (dir.LengthSquared > 0.001f)
                {
                    dir.Normalize();
                    Matrix4 lookAt = Matrix4.LookAt(Vector3.Zero, dir, Vector3.UnitY);
                    Transform.Rotation = Quaternion.Slerp(Transform.Rotation, lookAt.Inverted().ExtractRotation(), dt * 5f);
                }
            }
            else
            {
                Transform.Position = Transform.Position with { Y = ground };
                _settled = true;
                _settledY = ground;
                _jumpCooldown = 0f;
                _velY = 0f;
                _targetRotation = Transform.Rotation;
            }
        }
        else
        {
            bool isOnGround = Transform.Position.Y <= ground + 0.01f;

            if (isOnGround)
            {
                _velY = 0f;
                Transform.Position = Transform.Position with { Y = ground };

                if (_jumpCooldown > 0f)
                {
                    _jumpCooldown -= dt;
                }
                else
                {
                    _jumpCooldown = RandHelper.RandFloat(2, 4);
                    _velY = RandHelper.RandFloat(4, 5);

                    float randomAngle = RandHelper.RandFloat(0, MathF.PI * 2);
                    _targetRotation = Quaternion.FromAxisAngle(Vector3.UnitY, randomAngle);
                }
            }
            else
            {
                _velY -= 9.8f * dt;
            }

            Transform.Position += new Vector3(0f, _velY, 0f) * dt;

            if (Transform.Position.Y < ground)
            {
                Transform.Position = Transform.Position with { Y = ground };
                _velY = 0f;
            }

            Transform.Rotation = Quaternion.Slerp(Transform.Rotation, _targetRotation, dt * 5f);
        }
    }

    Vector3 GetBoundsSteeringForce()
    {
        Vector3 force = default;
        var halfSize = Onstage.Globals.Worldspawn.TerrainSize / 2f;
        if (Transform.Position.X < -halfSize)
            force.X += cfg.turnFactor;
        if (Transform.Position.X > halfSize)
            force.X -= cfg.turnFactor;
        if (Transform.Position.Z < -halfSize)
            force.Z += cfg.turnFactor;
        if (Transform.Position.Z > halfSize)
            force.Z -= cfg.turnFactor;

        float groundHeight = Onstage.Globals.Worldspawn.SampleHeight(Transform.Position);
        if (Transform.Position.Y < groundHeight + 3f)
            force.Y += cfg.turnFactor * 2;
        if (Transform.Position.Y > Onstage.Globals.Worldspawn.TerrainHeight * 1.5f)
            force.Y -= cfg.turnFactor;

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
            if (distance <= cfg.safeRadius)
            {
                proximity.Add(other);
                close.Add(other);
            }
            //perhaps its only in the sensory radius
            else if (distance <= cfg.sensoryRadius)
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
                else if (att.Strength >= 5f)
                {
                    _docileTarget = att.Position;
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
            if (hit.Distance < cfg.avoidanceLookahead)
            {
                float forceFactor = 1.0f - (hit.Distance / cfg.avoidanceLookahead);
                return hit.Normal * forceFactor;
            }
        }

        return default;
    }

    public void Rescue()
    {
        _state = BoidState.Rescued;
    }


    public override void OnDestroyed()
    {
        base.OnDestroyed();
        manager.RemoveBoid(this);

    }

    public static Vector3 GetVibrant()
    {
        float high = 1.0f;
        float low = (float)(Random.Shared.NextDouble() * 0.2);
        float mid = (float)Random.Shared.NextDouble();

        return Random.Shared.Next(6) switch
        {
            0 => new(high, mid, low),
            1 => new(high, low, mid),
            2 => new(mid, high, low),
            3 => new(low, high, mid),
            4 => new(mid, low, high),
            _ => new(low, mid, high)
        };
    }
}

public enum BoidState
{
    Normal_AI,
    Docile,
    Rescued,

    Dead,

}


class BoidConfig
{
    public float maxSpeed = 10;
    public float minSpeed = 3;

    public float safeRadius = 10f;
    public float sensoryRadius = 15f;

    public float separationStrength = 3.2f;
    public float alignmentStrength = 0.08f;
    public float cohesionStrength = 0.3f;

    public float turnFactor = 3f;

    public float avoidanceStrength = 25f;
    public float avoidanceLookahead = 10f;
}