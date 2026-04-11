using OpenTK.Mathematics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using Terr3D.Client;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.World;
using Terr3D.Server.WorldGen;
using Terr3D.Utils;

namespace Terr3D.Server.Entities;

/// <summary>
/// This entity is crucial for the correct runtime. It manages common features of the engine, like the terrain, skybox and other very important things. 
/// The engine will not function without this entity
/// </summary>
public class WorldSpawn : Entity
{
    //How is the terrain map transformed to world coordinates
    public const float HorizontalPixelUnits = 0.5f;
    public const float VerticalPixelUnits = 0.05f;

    public float TerrainHeight => VerticalPixelUnits * 255;
    public float TerrainSize { get; private set; }

    public Vector3 Pivot => new(-TerrainSize / 2f, 0, -TerrainSize / 2f);

    Image<Rgba32> terrainMap;


    public Entity Sun;

    public Vector3 SunDir => Vector3.Transform(Vector3.UnitZ, Sun.Transform.Rotation);

    List<TerrainEntity> terrainEntities = [];
    public List<TerrainEntity> TerrainEntities => terrainEntities;

    List<ModelEntity> modelEntities = [];
    public List<ModelEntity> ModelEntities => modelEntities;
    

    FrustumCulling frustumCulling;

    public bool debugCulling = false;

    public WorldSpawn(Scene scene, string name, string terrainMapPath) : base(scene, name)
    {
        terrainMap = Image.Load<Rgba32>(terrainMapPath);

        if (terrainMap.Width != terrainMap.Height)
        {
            throw new Exception("Terrain map has to be a square!");
        }

        //Store terrain size in units (meters)
        TerrainSize = terrainMap.Width * HorizontalPixelUnits;
        Diagnostics.Info("Begin terrain generation...");
        GenerateChunks();
        PopulateTerrain();

        //Construct the quad tree
        frustumCulling = new(this);
        Diagnostics.Info("Generating culling data...");
        frustumCulling.Construct();

        //Add a sky quad
        AddRenderer(ResourceManager.Shaders.sky, ResourceManager.Meshes.skyQuad);
        Sun = new EmptyEntity(scene, "The sun");
        Sun.Transform.Rotation = Quaternion.FromAxisAngle(Vector3.UnitX, MathHelper.DegreesToRadians(-90f));

        scene.SceneRegistry.SetWorldSpawn(this);
    }
    void GenerateChunks()
    {
        var chunks = WorldGenerator.GenerateTerrainMesh(this);
        var mat = new ShadedMaterial()
        {
            diffuse = new Vector3(43, 115, 33) / 255f,
            specular = new Vector3(17, 46, 13) / 255f,
            shininess = 5f
        };

        //spawn a terrain entity for each chunk
        foreach (var (mesh, pos, heightData) in chunks)
        {
            var ent = new TerrainEntity(Onstage, "Terrain Chunk", heightData);
            ent.Transform.Position = new(pos.X, 0, pos.Y);
            var r = ent.AddRenderer(ResourceManager.Shaders.shaded, mesh, true);
            r.material = mat;
            terrainEntities.Add(ent);
            ent.Transform.SetParent(Transform);
        }
    }

    void PopulateTerrain()
    {
        WorldGenerator.PopulateWithModels(this, modelEntities, terrainMap);
    }


    /// <summary>
    /// Returns all visible static renderers
    /// </summary>
    public Renderer[] GetVisibleStaticRenderers()
    {
        var r = frustumCulling.GetVisibleStaticRenderers(debugCulling ? Onstage.SceneRegistry.PlayerCam : Onstage.SceneRegistry.CurrentCamera);
        Onstage.SceneRegistry.Canvas.RenderLabel($"Culling {r.Length}/{terrainEntities.Count + modelEntities.Count}({terrainEntities.Count} + {modelEntities.Count})", 3);
        return r;
    }

    public override void OnUpdate(float dt)
    {
        //rotate the sun
        Onstage.SceneRegistry.Canvas.RenderLabel($"Day value {SunDir.Y * 0.5f + 0.5f}", 1);
        base.OnUpdate(dt);
        float rot = 0.01f;
        if (EngineWindow.Instance.KeyboardState.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.PageDown))
            rot = 1;
        if (EngineWindow.Instance.KeyboardState.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.PageUp))
        {
            rot = -1;
        }
        Quaternion rotationDelta = Quaternion.FromAxisAngle(Vector3.UnitX, rot * dt);
        Sun.Transform.Rotation *= rotationDelta;
        Sun.Transform.Rotation.Normalize();

    }

    /// <summary>
    /// Returns the TerrainEntity at the specified world space coordinates
    /// </summary>
    /// <param name="x">The x coordinate</param>
    /// <param name="z">The z coordinate</param>
    /// <returns>The terrain entity at that pos</returns>
    public TerrainEntity GetTerrainEntityAt(float x, float z)
    {
        int sqr = (int)MathF.Sqrt(TerrainEntities.Count);
        float chunkSize = TerrainSize / sqr;

        int e_x = (int)((x + TerrainSize / 2f) / chunkSize);
        int e_z = (int)((z + TerrainSize / 2f) / chunkSize);

        return TerrainEntities[e_x * sqr + e_z];
    }


    /// <summary>
    /// Converts a Vector3 world position to normalised map space
    /// </summary>
    /// <param name="pos">The world position</param>
    /// <returns>The position in the normalised map space coordinates</returns>
    public Vector2 WorldToNormalisedMapSpace(Vector3 pos)
    {
        var terrainSpace = pos - Pivot;
        return terrainSpace.Xz / TerrainSize;
    }

    /// <summary>
    /// Converts a Vector2 normalised map space to world position
    /// </summary>
    /// <param name="pos">The NMS position</param>
    /// <returns>The world space position</returns>
    public Vector2 NormalisedMapSpaceToWorld(Vector2 pos)
    {
        var mapSpace = pos * TerrainSize;
        return mapSpace + Pivot.Xz;
    }

    /// <summary>
    /// Samples height at the specified Vector3 world position
    /// </summary>
    /// <param name="worldPos">The position in world</param>
    /// <returns>World space height at that position</returns>
    public float SampleHeight(Vector3 worldPos)
    {
        var mapSpacePos = WorldToNormalisedMapSpace(worldPos) * (terrainMap.Width - 1);
        float height = WorldHelpers.SampleBilinearHeight(terrainMap, mapSpacePos.X, mapSpacePos.Y);

        return height * TerrainHeight;
    }

    /// <summary>
    /// Samples height at the specified X,Z world position (ignoring Y axis)
    /// </summary>
    /// <param name="worldPos">The position in the world (X,Z)</param>
    /// <returns>World space height at that position</returns>
    public float SampleHeight(Vector2 worldPos)
    {
        return SampleHeight(new Vector3(worldPos.X, 0, worldPos.Y));
    }

    /// <summary>
    /// Samples height at the specified Vector3 world position
    /// USES GAUSSIAN BLUR! VERY SLOW!
    /// </summary>
    /// <param name="worldPos">The position in world</param>
    /// <returns>World space height at that position</returns>
    public float SampleHeightSlow(Vector3 worldPos)
    {
        var mapSpacePos = WorldToNormalisedMapSpace(worldPos) * (terrainMap.Width - 1);
        float height = WorldHelpers.SampleGaussianHeight(terrainMap, mapSpacePos.X, mapSpacePos.Y);

        return height * TerrainHeight;
    }

    /// <summary>
    /// Samples height at the specified X,Z world position (ignoring Y axis)
    /// USES GAUSSIAN BLUR! VERY SLOW!
    /// </summary>
    /// <param name="worldPos">The position in the world (X,Z)</param>
    /// <returns>World space height at that position</returns>
    public float SampleHeightSlow(Vector2 worldPos)
    {
        return SampleHeightSlow(new Vector3(worldPos.X, 0, worldPos.Y));
    }

    public Vector3 GetTerrainNormal(Vector3 position, float delta = 0.1f)
    {
        float left = SampleHeight(position + new Vector3(-delta, 0, 0));
        float right = SampleHeight(position + new Vector3(delta, 0, 0));
        float back = SampleHeight(position + new Vector3(0, 0, -delta));
        float forward = SampleHeight(position + new Vector3(0, 0, delta));

        Vector3 normal = new Vector3(left - right, 2f * delta, back - forward);

        return normal.Normalized();
    }
}