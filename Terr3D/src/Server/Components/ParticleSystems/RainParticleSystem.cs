using System.Runtime.InteropServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Shared;

namespace Terr3D.Server.Components;

public class RainParticleSystem : ParticleSystem
{
    readonly Vector3 _extents = new(15, 10, 15);
    float[] _obstacles;
    const float rainSpawnHeightExtension = 1;

    public float intensity = 0;


    public RainParticleSystem(int numParticles = 5000) : base(numParticles, ResourceManager.Textures[ResRegistry.Textures.Particle])
    {
        _obstacles = new float[numParticles];
        colour = new Vector3(221, 232, 197) / 255f;
    }

    float RandomValNegToPos()
    {
        return Random.Shared.NextSingle() * 2 - 1;
    }
    float RandomValNormalised()
    {
        return Random.Shared.NextSingle();
    }

    private void ResetParticle(int i)
    {
        ref var pos = ref _instances[i].Position;
        pos = new Vector3(
            RandomValNegToPos(),
            1 + RandomValNormalised() * rainSpawnHeightExtension,
            RandomValNegToPos()
        ) * _extents + Entity.Transform.Position;

        _instances[i].Scale = RandomValNormalised() * 0.5f + 0.5f;
        _instances[i].Alpha = (RandomValNormalised() * 0.3f + 0.1f) * intensity;

        if(Entity.Onstage.Partitioner.Raycast(new(pos, -Vector3.UnitY), out var hit))
            _obstacles[i] = hit.Position.Y;
        else
            _obstacles[i] = -100;
        
    }

    public override void OnUpdate(float dt)
    {
        var max = Entity.Transform.Position + _extents;
        var min = Entity.Transform.Position - _extents;
        for (int i = 0; i < _count; i++)
        {
            ref var instance = ref _instances[i];
            instance.Position.Y -= 50 * dt;
            if (
                instance.Position.Y < min.Y / 2 ||

                instance.Position.X < min.X ||
                instance.Position.Z < min.Z ||
                instance.Position.X > max.X ||
                instance.Position.Z > max.Z ||

                instance.Position.Y < _obstacles[i]
            )
            {
                ResetParticle(i);
            }
        }
    }


    public override void OnInitialise()
    {
        for (int i = 0; i < _count; i++)
        {
            ResetParticle(i);
        }
    }
}