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


    public BoidManager(Scene scene, string name) : base(scene, name, true)
    {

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