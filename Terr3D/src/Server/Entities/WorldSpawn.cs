using OpenTK.Mathematics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.World;
using Terr3D.Server.WorldGen;

namespace Terr3D.Server.Entities;


public class WorldSpawn : Entity
{

    public const float TerrainHeight = 5;
    public const float TerrainSize = 16;

    Image<Rgba32> terrainMap;

    Renderer renderer;



    public WorldSpawn(Scene scene, string name, string terrainMapPath) : base(scene, name)
    {
        Transform.Position = new(-8,0,-8);
        terrainMap = Image.Load<Rgba32>(terrainMapPath);

        if(terrainMap.Width != terrainMap.Height)
        {
            throw new Exception("Terrain map has to be a square!");
        }

        renderer = AddComponent<Renderer>();
        renderer.mesh = WorldGenerator.GenerateTerrainMesh(this);
        renderer.ShaderProgramID = ResourceManager.UnlitShaderFog;
    }

    public Vector2 WorldToMapSpace(Vector3 pos)
    {
        var terrainSpace = pos - Transform.Position;
        return terrainSpace.Xz / TerrainSize;
    }

    public float SampleHeight(Vector3 v)
    {
        var mapSpacePos = WorldToMapSpace(v) * terrainMap.Width;
        float height = WorldHelpers.SampleBilinear(terrainMap, mapSpacePos.X, mapSpacePos.Y).R / 255f;

        return height * TerrainHeight;
    }

    public float SampleHeight(Vector2 v)
    {
        return SampleHeight(new Vector3(v.X, 0, v.Y));
    }
}