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

    public BoidBait(Scene scene, string name) : base(scene, name, false)
    {
        _renderer = AddComponent(new Renderer(ResourceManager.Shaders[ResRegistry.Shaders.Shaded], ResourceManager.Meshes[ResRegistry.Meshes.Cube]));
        _renderer.material = new ShadedMaterial()
        {
            diffuse = (1.0f, 0.5f, 0.0f), // Orange bait
            specular = (1, 1, 1),
            shininess = 32
        };
        Transform.Scale = new Vector3(0.2f, 0.2f, 0.2f);

        _physics = AddComponent<Physics>();
        _physics.Friction = 5.0f;
        _physics.Drag = 0.5f;

        _physics.Collider = AddComponent(new AABB_Collider(Transform.Scale, Vector3.Zero, false));
    }

    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);

        if (!_hasLanded && _physics.IsGrounded)
        {
            
            _hasLanded = true;
            //register as attractor
            var manager = Onstage.SceneRegistry.Worldspawn.boidManager;
            float attraction = 1.5f;
            bool isSafe = Onstage.Partitioner.Raycast(new(Transform.Position, Vector3.UnitY), out _);
            if(isSafe)
            {
                //safe space //TODO: landing does not mean not moving anymore
                attraction = 20f;
            }
            _attractionPoint = new AttractionPoint(() => Transform.Position, attraction);
            manager.AttractionPoints.Add(_attractionPoint);

            smoke = new EmptyEntity(Onstage, "", false);
            smoke.AddComponent(new SmokeParticleSystem(isSafe ? new Vector4(127, 180, 184, 127) / 255f : new Vector4(255, 218, 184, 127) / 255f));
            smoke.Transform.Position = Transform.Position;
            smoke.Transform.SetParent(Transform);
        }

        //check if player picks it up
        var player = Onstage.SceneRegistry.LocalPlayer;
        if (_hasLanded)
        {
            float dist = Vector3.Distance(Transform.Position, player.Transform.Position);
            if (dist < 0.1f)
            {
                Cleanup();
                Destroy();
            }
            else if (dist < 2f)
            {
                _physics.Push((player.Transform.Position - Transform.Position) * 50f * dt);
            }
        }
    }

    public void Cleanup()
    {
        if(smoke != null)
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
