using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Shared;
using Terr3D.Utils;

namespace Terr3D.Server.Components;

public class VolumeComponent : Component
{
    public Volume Volume {get; private set;}

    public bool CollidesWith(VolumeComponent other)
    {
        if(other == this)
        {
            Diagnostics.Warn("Checking collision against the same volume!");
            return true;
        }
        throw new NotImplementedException("Seru na to teĎ");

    }
}