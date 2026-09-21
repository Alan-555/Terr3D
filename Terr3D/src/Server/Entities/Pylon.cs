using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;

/// <summary>
/// A pylon that rescues boids by attracting them and sending them to the sky.
/// </summary>
public class PointPylon : Entity
{
    private Renderer _renderer;
    private AttractionPoint _attractionPoint;
    private const float RescueRadius = 5f;
    private const float AttractionStrength = 3f;

    BoidManager manager;

    public PointPylon(Scene scene, string name) : base(scene, name, true)
    {
        _renderer = AddComponent(new Renderer(ResourceManager.Shaders[ResourceIndex.Shaders.Shaded], ResourceManager.Meshes[ResourceIndex.Meshes.Cube], RendererClass.RENDERER_STATIC));
        _renderer.material = new ShadedMaterial()
        {
            diffuse = (0.2f, 0.8f, 1.0f),
            specular = (1, 1, 1),
            shininess = 64
        };
        Transform.Scale = new Vector3(1.0f, 10.0f, 1.0f);
        
        manager = Onstage.Globals.Worldspawn.BoidManager;
        _attractionPoint = new AttractionPoint(() => Transform.Position, 0);
        manager.AttractionPoints.Add(_attractionPoint);

        //AddComponent(new BoxCollider(Transform.Scale, new(), false));
    }

    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);

        if(Vector3.Distance(Transform.Position, Onstage.Globals.Player.LocalPlayer.Transform.Position) > 10)
        {
            _attractionPoint.Strength = 0;
            return;
        }
        else
        {
            _attractionPoint.Strength = AttractionStrength;
        }

        foreach (var boid in manager.Boids)
        {
            if (boid.State is BoidState.Rescued or BoidState.Dead || boid.IsDestroyed) continue;

            float dist = Vector3.Distance(Transform.Position, boid.Transform.Position);
            if (dist < RescueRadius)
            {
                Onstage.Globals.Environment.Weather.BoidRescued();
                boid.Rescue();
                boid.RescueCenter = Transform.Position;
            }
        }
    }

    public override void OnDestroyed()
    {
        manager.AttractionPoints.Remove(_attractionPoint);
    }
}
