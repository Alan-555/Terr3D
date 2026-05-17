using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.Shared;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;


public class Gameplay : Entity
{
    public CloudHazard hazardCloud {get; private set;}
    public Gameplay(Scene scene) : base(scene, "Gameplay", false)
    {
        hazardCloud = new (Onstage, "t", 20);
        hazardCloud.Transform.Position = new(100,0,100);
    }


    public bool ShouldBeDamaged(Vector3 position)
    {
        if(Onstage.SceneRegistry.EnvWeather.IsStormDamaging || Vector3d.Distance(position with {Y = 0}, hazardCloud.Transform.Position with {Y = 0}) <= hazardCloud._radius)
        {
            //are we in cover?
            return !Onstage.Partitioner.Raycast(new(position, Vector3.UnitY), out _);
        }
        return false;
    }
}