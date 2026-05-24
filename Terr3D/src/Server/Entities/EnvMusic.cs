using Terr3D.Server.Shared;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;

public class EnvMusic : Entity, IUpdates
{
    public EnvMusic(Scene scene, string trackName) : base(scene, "EnvMusic$", false)
    {
    }
}