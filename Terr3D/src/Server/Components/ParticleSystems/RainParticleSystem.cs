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

    private float _radius = 0;

    public RainParticleSystem(int numParticles = 5000, float radius = 0) : base(numParticles, ResourceManager.Textures[ResRegistry.Textures.Particle])
    {
        _obstacles = new float[numParticles];
        colour = new Vector4(221, 232, 197, 255) / 255f;
        _radius = radius;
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
        pos = PickPos() + Entity.Transform.Position;

        _instances[i].Scale = new Vector3(RandomValNormalised() * 0.5f + 0.5f + 0.2f) * new Vector3(0.1f, 1f, 0.1f);
        _instances[i].Alpha = (RandomValNormalised() * 0.3f + 0.1f) * intensity;

        if (Entity.Onstage.Partitioner.Raycast(new(pos, -Vector3.UnitY), out var hit))
            _obstacles[i] = hit.Position.Y;
        else
            _obstacles[i] = -100;

    }

    private Vector3 PickPos()
    {
        
        if (_radius != 0)
        {
            float angle = RandomValNormalised() * MathF.PI * 2;
            float dirX = MathF.Cos(angle);
            float dirZ = MathF.Sin(angle);

            float uniformRadius = MathF.Sqrt(RandomValNormalised()) * _radius;

            float spawnY = RandomValNegToPos() * rainSpawnHeightExtension * 2 - rainSpawnHeightExtension;
            return new Vector3(dirX * uniformRadius, spawnY, dirZ * uniformRadius);
        }
        else
        {
            return new Vector3(
                RandomValNegToPos(),
                1 + RandomValNormalised() * rainSpawnHeightExtension,
                RandomValNegToPos()
            ) * _extents;
        }
    }

    public override void OnUpdate(float dt)
    {
        var max = Entity.Transform.Position + _extents;
        var min = Entity.Transform.Position - _extents;
        for (int i = 0; i < _count; i++)
        {
            ref var instance = ref _instances[i];
            instance.Position.Y -= 50 * dt;
            if (_radius == 0)
            {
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
            else
            {
                if (instance.Position.Y < 0 ||
                    instance.Position.Y < _obstacles[i]
                )
                {
                    ResetParticle(i);
                }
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