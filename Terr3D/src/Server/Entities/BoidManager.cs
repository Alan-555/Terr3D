using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.Shared;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;


public class BoidManager : Entity
{
    List<Boid> _boids = [];

    public List<Boid> Boids => _boids;

    public List<(Func<Vector3> GetPos, float Strength)> AttractionPoints { get; } = [];


    public BoidManager(Scene scene, string name) : base(scene, name, true)
    {

    }
    public override void OnUpdate(float dt)
    {
        //cache the attraction points
        var evaluatedAttractions = AttractionPoints.Select(p => (p.GetPos(), p.Strength)).ToArray();

        //ensure some instruction caching
        foreach(var boid in _boids)
        {
            boid.UpdateBoid(dt, evaluatedAttractions);
        }
    }

    public void SpawnBoids(int num, int radius)
    {
        for(int i = 0; i < num; i++)
        {
            Vector3 pos = new(Random.Shared.Next(radius)*0.5f - 0.5f,Random.Shared.Next(radius)*0.5f - 0.5f,Random.Shared.Next(radius)*0.5f - 0.5f);
            Boid b = new(Onstage, "Boid "+i, this);
            b.Transform.Position = pos;
            _boids.Add(b);
        }
    }
}