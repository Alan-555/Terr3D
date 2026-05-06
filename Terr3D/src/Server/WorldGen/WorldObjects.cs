using OpenTK.Mathematics;
using Terr3D.Client.Resources;

namespace Terr3D.Server.WorldGen;


public static class WorldObjects
{

    public const int Tree = 1;
    public const int Rock = 2;
    public const int Dragon = 3;

    static readonly ShadedMaterial treeMaterial = new()
    {
        diffuse = (0.5f, 0.5f, 0.5f),
        specular = (0.1f, 0.1f, 0.1f),
        shininess = 0,
        albedo = ResourceManager.Textures.tree
    };

    static readonly ShadedMaterial stoneMaterial = new()
    {
        diffuse = new Vector3(1, 1, 1) / 1.5f,
        specular = new Vector3(1, 1, 1) / 5f,
        albedo = ResourceManager.Textures.emptyWhite,
        shininess = 0.1f
    };
    static readonly ShadedMaterial dragonMaterial = new()
    {
        diffuse = new Vector3(0.1f, 0.1f, 0.1f),
        specular = new Vector3(255, 0, 221) / 255f,
        albedo = ResourceManager.Textures.emptyWhite,
        shininess = 64f
    };

    public static (Mesh mesh, Material material) GetObjectObjectFor(byte i)
    {
        return i switch
        {
            Tree   => (ResourceManager.Meshes.tree, treeMaterial),
            Rock   => (ResourceManager.Meshes.rock, stoneMaterial),
            Dragon => (ResourceManager.Meshes.majesticDragon, dragonMaterial),
            _ => throw new ArgumentOutOfRangeException(nameof(i)),
        };
    }
}