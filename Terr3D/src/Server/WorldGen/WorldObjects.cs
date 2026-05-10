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
        albedo = ResourceManager.Textures[Resources.Textures.Tree]
    };

    static readonly ShadedMaterial stoneMaterial = new()
    {
        diffuse = new Vector3(1, 1, 1) / 1.5f,
        specular = new Vector3(1, 1, 1) / 5f,
        albedo = ResourceManager.Textures[Resources.Textures.EmptyWhite],
        shininess = 0.1f
    };
    static readonly ShadedMaterial dragonMaterial = new()
    {
        diffuse = new Vector3(0.1f, 0.1f, 0.1f),
        specular = new Vector3(255, 0, 221) / 255f,
        albedo = ResourceManager.Textures[Resources.Textures.EmptyWhite],
        shininess = 64f
    };

    public static (Mesh mesh, Material material)? GetObjectObjectFor(byte i)
    {
        return i switch
        {
            Tree   => (ResourceManager.Meshes[Resources.Meshes.Tree], treeMaterial),
            Rock   => (ResourceManager.Meshes[Resources.Meshes.Rock], stoneMaterial),
            Dragon => (ResourceManager.Meshes[Resources.Meshes.Dragon], dragonMaterial),
            _ => null,
        };
    }
}