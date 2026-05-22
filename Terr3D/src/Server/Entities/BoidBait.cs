using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;

/// <summary>
/// A bait entity that attracts boids when it lands on the ground.
/// </summary>
public class BoidBait : Entity
{
    private Physics _physics;
    private Renderer _renderer;
    private AttractionPoint? _attractionPoint;
    private bool _hasLanded = false;

    EmptyEntity smoke;

    bool _isBeingHeld = false;

    public BoidBait(Scene scene, string name, bool held = false) : base(scene, name, false)
    {
        _isBeingHeld = held;
        if (!held)
        {
            _renderer = AddComponent(new Renderer(ResourceManager.Shaders[ResRegistry.Shaders.Shaded], ResourceManager.Meshes[ResRegistry.Meshes.Cube]));
            _renderer.material = new ShadedMaterial()
            {
                diffuse = (1.0f, 0.5f, 0.0f), // Orange bait
                specular = (1, 1, 1),
                shininess = 32
            };
            _physics = AddComponent<Physics>();
            _physics.Friction = 5.0f;
            _physics.Drag = 0.5f;

            _physics.Collider = AddComponent(new AABB_Collider(Transform.Scale, Vector3.Zero, false));
        }
        Transform.Scale = new Vector3(0.2f, 0.2f, 0.2f);


    }

    public void ChangeStrength(bool isNowStrong)
    {
        Cleanup();
        _hasLanded = false;
        StartAttracting(isNowStrong);
    }

    public void StartAttracting(bool isStrong = false)
    {
        if (_hasLanded) return;
        _hasLanded = true;

        //register as attractor
        var manager = Onstage.SceneRegistry.Worldspawn.boidManager;
        float attraction = isStrong ? 7f : 1.5f;
        _attractionPoint = new AttractionPoint(() => Transform.Position, attraction);
        manager.AttractionPoints.Add(_attractionPoint);
        smoke = new EmptyEntity(Onstage, "", false);
        var s = smoke.AddComponent(new SmokeParticleSystem(isStrong ? new Vector4(127, 180, 184, 127) / 255f : new Vector4(255, 218, 184, 127) / 255f));
        smoke.Transform.Position = Transform.Position;
        smoke.Transform.SetParent(Transform);
        s.StartScale = 0.1f;
        s.EndScale = 0.5f;
        s.Lifetime = 1f;
    }

    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);

        if (!_isBeingHeld && !_hasLanded && _physics.IsGrounded)
        {
            bool isSafe = Onstage.Partitioner.Raycast(new(Transform.Position, Vector3.UnitY), out _);
            StartAttracting(isSafe);
        }

        var player = Onstage.SceneRegistry.LocalPlayer;
        //check if player picks it up
        if (!_isBeingHeld && _hasLanded && player.RequestPickUp)
        {
            float dist = Vector3.Distance(Transform.Position, player.Transform.Position);
            if (dist < 0.5f)
            {
                Cleanup();
                Destroy();
            }
            else if (dist < 2f)
            {
                _physics.Push((player.Transform.Position - Transform.Position) * 10f * dt);
            }
        }
    }

    public void Cleanup()
    {
        if (smoke != null)
        {
            smoke.GetComponent<SmokeParticleSystem>()!.doEmit = false;
            smoke.Transform.RemoveParent();
        }


        if (_attractionPoint != null)
        {
            var manager = Onstage.SceneRegistry.Worldspawn.boidManager;
            manager.AttractionPoints.Remove(_attractionPoint);
            _attractionPoint = null;
        }
    }
}
