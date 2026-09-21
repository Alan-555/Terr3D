using OpenTK.Mathematics;
using Terr3D.Client;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.Shared;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;


public class Gameplay : Entity, IGameplayProvider
{

    List<Event> events;
    public CloudHazard hazardCloud { get; private set; }
    Entity _sun;

    public Vector3 SunDir => Vector3.Transform(Vector3.UnitZ, _sun.Transform.Rotation);

    float DayValue => SunDir.Y * 0.5f + 0.5f;

    Environment env;


    public const float DayDurationSeconds = 7.5f * 60;
    public const float NightAccelerationThreshold = 0.5f;
    public const float NightMinSpeedFactor = 0.1f;
    public const float InitialSunRotationDegrees = 200f;

    private float _inWorldDays;

    public float TotalInWorldDays => _inWorldDays;

    public Gameplay Logic => this;

    public bool IsGlobalGodMode = false;

    public Gameplay(Scene scene) : base(scene, "Gameplay", false)
    {
        Register();
        hazardCloud = new(Onstage, "CloudHazard", 20);
        hazardCloud.Transform.Position = new(100, 0, 0);
        _sun = Onstage.Globals.Get<IEnvironmentProvider>().Sun;

        _sun.Transform.Rotation = Quaternion.FromAxisAngle(Vector3.UnitX, MathHelper.DegreesToRadians(InitialSunRotationDegrees));
        
        // Match in-world time to the sun's starting position
        _inWorldDays = InitialSunRotationDegrees / 360f;

        env = Onstage.Globals.Environment.Weather;

        events = new()
        {
            new(0.9f, ()=>env.StartStorm(10)),
            new(1.2f, ()=>env.StopStorm()),
            new(2.05f, ()=>env.StartEndgameStorm()),
        };
    }

    public void Register()
    {
        Onstage.Globals.Register<IGameplayProvider>(this);
    }


    public bool ShouldBeDamaged(Vector3 position, bool noRaycast = false)
    {
        if(IsGlobalGodMode) return false;
        if(env.IsEndgameStrom) return true;
        if (Onstage.Globals.Environment.Weather.IsStormDamaging || Vector3d.Distance(position with { Y = 0 }, hazardCloud.Transform.Position with { Y = 0 }) <= hazardCloud._radius)
        {
            if(noRaycast) return true;
            //are we in cover?
            return !Onstage.Partitioner.Raycast(new(position, Vector3.UnitY), out _);
        }
        return false;
    }

    public override void OnUpdate(float dt)
    {
        Onstage.Globals.Get<ICanvasProvider>().RenderLabel($"Day value {DayValue:n2}", 1);
        Onstage.Globals.Get<ICanvasProvider>().RenderLabel($"In-World Days {TotalInWorldDays:n3}", 2);

        base.OnUpdate(dt);
        
        float speedUp = 1.0f;
        if (DayValue < NightAccelerationThreshold)
        {
            speedUp = Math.Max(DayValue, NightMinSpeedFactor) / NightAccelerationThreshold;
        }

        float angularVelocity = MathF.Tau / (DayDurationSeconds * speedUp);
        
        float rotationAmount = angularVelocity * dt;
        Quaternion rotationDelta = Quaternion.FromAxisAngle(Vector3.UnitX, rotationAmount);
        
        _sun.Transform.Rotation *= rotationDelta;
        _sun.Transform.Rotation.Normalize();

        _inWorldDays += rotationAmount / MathF.Tau;

        RunEvents();
    }

    void RunEvents()
    {
        List<Event> toRemove = [];
        foreach(var ev in events){
            if(ev.Time <= _inWorldDays)
            {
                ev.Action();
                toRemove.Add(ev);
            }
        }

        foreach(var ev in toRemove)
        {
            events.Remove(ev);
        }
    }
}

struct Event(float time, Action action)
{
    public float Time = time;
    public Action Action = action;
}