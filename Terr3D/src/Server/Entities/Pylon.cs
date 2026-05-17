using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;

/// <summary>
/// A pylon that rescues boids by attracting them and sending them to the sky.
/// </summary>
public class Pylon : Entity
{
    private Renderer _renderer;
    private AttractionPoint _attractionPoint;
    private const float RescueRadius = 3.0f;
    private const float AttractionStrength = 15.0f;

    public Pylon(Scene scene, string name) : base(scene, name, true)
    {
        // Tall pylon visual
        _renderer = AddComponent(new Renderer(ResourceManager.Shaders[ResRegistry.Shaders.Shaded], ResourceManager.Meshes[ResRegistry.Meshes.Cube]));
        _renderer.material = new ShadedMaterial()
        {
            diffuse = (0.2f, 0.8f, 1.0f), // Cyan energy pylon
            specular = (1, 1, 1),
            shininess = 64
        };
        Transform.Scale = new Vector3(1.0f, 10.0f, 1.0f);
        
        // Register as attractor
        var manager = Onstage.SceneRegistry.Worldspawn.boidManager;
        _attractionPoint = new AttractionPoint(() => Transform.Position, AttractionStrength);
        manager.AttractionPoints.Add(_attractionPoint);
    }

    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);

        // Check for boids to rescue
        var manager = Onstage.SceneRegistry.Worldspawn.boidManager;
        foreach (var boid in manager.Boids)
        {
            if (boid.IsRescued || boid.IsDestroyed) continue;

            float dist = Vector3.Distance(Transform.Position, boid.Transform.Position);
            if (dist < RescueRadius)
            {
                // Rescue!
                boid.IsRescued = true;
                boid.RescueCenter = Transform.Position;
            }
        }
    }

    public override void OnDestroyed()
    {
        var manager = Onstage.SceneRegistry.Worldspawn.boidManager;
        manager.AttractionPoints.Remove(_attractionPoint);
    }
}
