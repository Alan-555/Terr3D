using OpenTK.Mathematics;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;


public class EmptyEntity : Entity
{
    public EmptyEntity(Scene scene, string name) : base(scene, name)
    {
    }
}

public class TerrainEntity : EmptyEntity
{
    public float maxHeight, minHeight;
    public TerrainEntity(Scene scene, string name, Vector2 heightData) : base(scene, name)
    {
        minHeight = heightData.X;
        maxHeight = heightData.Y;
    }
}