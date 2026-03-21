using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Utils;

namespace Terr3D.Server.Components;

public class Volume : Component
{
    public Vector3 Extents { get; set; } = Vector3.One;

    public bool CollidesWith(Volume other)
    {
        if(other == this)
        {
            Diagnostics.Warn("Checking collision against the same volume!");
            return true;
        }
        throw new NotImplementedException("Seru na to teĎ");

    }
}