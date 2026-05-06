using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;


public class BoidManager : Entity
{
    Boid[] _boids = [];

    public Boid[] Boids => _boids;

    public int NumBoids => Boids.Length;

    public BoidManager(Scene scene, string name) : base(scene, name)
    {

    }

    public void SpawnBoids(int num, int radius)
    {
        _boids = new Boid[num];
        for(int i = 0; i < num; i++)
        {
            Vector3 pos = new(Random.Shared.Next(radius)*0.5f - 0.5f,Random.Shared.Next(radius)*0.5f - 0.5f,Random.Shared.Next(radius)*0.5f - 0.5f);
            Boid b = new(Onstage, "Boid "+i, this);
            b.Transform.Position = pos;
            Onstage.SceneRegistry.RegisterEntity(b);
            _boids[i] = b;
        }
    }
}