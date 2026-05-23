using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.Shared;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;

public class AttractionPoint(Func<Vector3> getPos, float strength, float radius = 0f)
{
    public Func<Vector3> GetPos { get; } = getPos;
    public float Strength { get; set; } = strength;
    public float Radius {get; set;} = radius;
}

public class BoidManager : Entity
{
    List<Boid> _boids = [];

    List<Boid> _toRemove = [];

    public List<Boid> Boids => _boids;

    public List<AttractionPoint> AttractionPoints { get; } = [];

    public int TotalBoids {get; private set;}
    public int RescuedBoids {get; private set;}

    public int PerishedBoids {get; private set;}


    public BoidManager(Scene scene, string name) : base(scene, name, true)
    {

    }

    public override void OnUpdate(float dt)
    {
        Onstage.SceneRegistry.Canvas.RenderLabel($"Boids: {RescuedBoids}/{TotalBoids}| -{PerishedBoids}",11);
        // Evaluate all attraction points once per frame
        var evaluatedAttractions = AttractionPoints.Select(p => (p.GetPos(), p.Strength, p.Radius)).ToArray();

        //ensure some instruction caching
        foreach(var boid in _boids)
        {
            boid.UpdateBoid(dt, evaluatedAttractions);
        }

        foreach(var boid in _toRemove)
        {
            _boids.Remove(boid);
        }
    }

    public void RescueBoid()
    {
        RescuedBoids++;
    }

    public void BoidDeath()
    {
        PerishedBoids++;
    }

    public void RemoveBoid(Boid boid)
    {
        _toRemove.Add(boid);
    }

    public void SpawnBoids(int num, int radius)
    {
        for(int i = 0; i < num; i++)
        {
            Vector3 pos = new(Random.Shared.Next(radius)*0.5f - 0.5f,Random.Shared.Next(radius)*0.5f - 0.5f,Random.Shared.Next(radius)*0.5f - 0.5f);
            Boid b = new(Onstage, "Boid$", this);
            b.Transform.Position = pos;
            _boids.Add(b);
            TotalBoids++;
        }
    }

    /// <summary>
    /// Spawns boids in multiple groups at random locations
    /// </summary>
    /// <param name="numGroups">Number of groups to spawn</param>
    /// <param name="boidsPerGroup">Average boids per group</param>
    /// <param name="variation">Random variation in group size (0.0 to 1.0)</param>
    /// <param name="spawnRadius">Radius of the sphere for each group</param>
    public void SpawnBoidGroups(int numGroups, int boidsPerGroup, float variation = 0.3f, float spawnRadius = 8f)
    {
        var terrainSize = Onstage.SceneRegistry.Worldspawn.TerrainSize;

        for (int g = 0; g < numGroups; g++)
        {
            float centerX = (Random.Shared.NextSingle() - 0.5f) * terrainSize;
            float centerZ = (Random.Shared.NextSingle() - 0.5f) * terrainSize;
            float baseY = Onstage.SceneRegistry.Worldspawn.SampleHeight(new Vector3(centerX, 0, centerZ));
            
            float centerY = baseY + 10f + Random.Shared.NextSingle() * 20f; 
            Vector3 groupCenter = new Vector3(centerX, centerY, centerZ);

            int count = (int)(boidsPerGroup * (1.0f + (Random.Shared.NextSingle() * 2f - 1f) * variation));
            count = Math.Max(1, count);

            for (int i = 0; i < count; i++)
            {
                Vector3 offset = new Vector3(
                    Random.Shared.NextSingle() * 2f - 1f,
                    Random.Shared.NextSingle() * 2f - 1f,
                    Random.Shared.NextSingle() * 2f - 1f
                );
                
                if (offset.LengthSquared > 1f) offset.Normalize();
                offset *= (Random.Shared.NextSingle() * spawnRadius);
                
                Vector3 pos = groupCenter + offset;

                Boid b = new(Onstage, $"Boid_G{g}_{i}_$", this);
                b.Transform.Position = pos;
                _boids.Add(b);
                TotalBoids++;
            }
        }
    }
}