using OpenTK.Mathematics;
using Terr3D.Client.Resources;

namespace Terr3D.Server.WorldGen;


public static class WorldObjects
{

    public const int Tree = 1;
    public const int Rock = 2;
    public const int Dragon = 3;

    public static readonly Dictionary<int, string> Models = new()
    {
        {Tree, "tree"},
        {Rock, "rock"},
        {Dragon, "dragon"}
    };

    static readonly ShadedMaterial treeMaterial = new()
    {
        diffuse = (0.5f, 0.5f, 0.5f),
        specular = (0.1f, 0.1f, 0.1f),
        shininess = 0,
        albedo = ResourceManager.Textures[ResRegistry.Textures.Tree]
    };

    static readonly ShadedMaterial stoneMaterial = new()
    {
        diffuse = new Vector3(1, 1, 1) / 1.5f,
        specular = new Vector3(1, 1, 1) / 5f,
        albedo = ResourceManager.Textures[ResRegistry.Textures.EmptyWhite],
        shininess = 0.1f
    };
    static readonly ShadedMaterial dragonMaterial = new()
    {
        diffuse = new Vector3(0.1f, 0.1f, 0.1f),
        specular = new Vector3(255, 0, 221) / 255f,
        albedo = ResourceManager.Textures[ResRegistry.Textures.EmptyWhite],
        shininess = 64f
    };
}