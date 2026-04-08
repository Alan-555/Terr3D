using OpenTK.Mathematics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using Terr3D.Client.Resources;
using Terr3D.Server.Entities;

namespace Terr3D.Server.WorldGen;

public class WorldGenerator
{
    //Number of chunks per axis
    public const int TrianglesPerChunk = 26;
    public const int TrianglesPerMeter = 5;

    public static List<(Mesh, Vector2, Vector2)> GenerateTerrainMesh(WorldSpawn worldSpawn)
    {
        var NumChunks = (int)Math.Ceiling(worldSpawn.TerrainSize * TrianglesPerMeter / TrianglesPerChunk);
        NumChunks = (int)MathF.Sqrt(FindPowerOfFour(NumChunks*NumChunks));
        List<(Mesh, Vector2, Vector2)> meshes = [];
        float step = worldSpawn.TerrainSize / NumChunks;
        var rootOffset = worldSpawn.Pivot;
        for (int x = 0; x < NumChunks; x++)
        {
            for (int z = 0; z < NumChunks; z++)
            {
                float px = x * step + rootOffset.X;
                float pz = z * step + rootOffset.Z;
                float h = 0;//(float)Random.Shared.NextDouble();
                var (terrainMesh, heightData) = GeneratePlane(TrianglesPerChunk, step,
                new(0,1,0),
                (x, z) => worldSpawn.SampleHeightSlow(new Vector2(x, z)) + h,
                (x, z) => worldSpawn.GetTerrainNormal((x,0,z),0.5f),
                new(px, 0, pz));
                meshes.Add((terrainMesh, (px, pz), heightData));
            }
        }

       return meshes;
    }

    private static int FindPowerOfFour(int n)
    {
        double exponent = Math.Log(n, 4);

        // Step 2: Get the floor and ceiling exponents
        int lowerExp = (int)Math.Floor(exponent);
        int upperExp = (int)Math.Ceiling(exponent);

        // Step 3: Calculate the actual powers
        int lowerPower = (int)Math.Pow(4, lowerExp);
        int upperPower = (int)Math.Pow(4, upperExp);

        // Step 4: Return the one with the minimum distance
        if (Math.Abs(n - lowerPower) <= Math.Abs(n - upperPower))
        {
            return lowerPower;
        }
        else
        {
            return upperPower;
        }
    }
    public static (Mesh, Vector2) GeneratePlane(int subdivisions, float size, Vector3 colour, Func<float, float, float> GetHeight, Func<float, float, Vector3> GetNormal, Vector3 origin)
    {
        float minHeight = int.MaxValue, maxHeight = int.MinValue;
        // Ensure we have at least 1 subdivision (1 quad = 2 triangles)
        int segments = Math.Max(1, subdivisions);

        // Vertices count is (segments + 1) ^ 2
        int vertexCount = (segments + 1) * (segments + 1);
        int triangleCount = segments * segments * 2;

        Vertex[] vertices = new Vertex[vertexCount];
        Triangle[] triangles = new Triangle[triangleCount];

        float step = size / segments;

        //Generate Vertices
        int vIndex = 0;
        for (int z = 0; z <= segments; z++)
        {
            for (int x = 0; x <= segments; x++)
            {
                float px_m = x * step;
                float pz_m = z * step;
                float px = px_m + origin.X;
                float pz = pz_m + origin.Z;

                var normal = GetNormal(px, pz);

                var height = GetHeight(px, pz);
                if(height > maxHeight)
                    maxHeight = height;
                else if(height < minHeight)
                    minHeight = height;
                vertices[vIndex++] = new Vertex(new Vector3(px_m, height, pz_m), colour, normal, (0,0));
            }
        }

        //Generate Triangles (Indices)
        int tIndex = 0;
        for (int z = 0; z < segments; z++)
        {
            for (int x = 0; x < segments; x++)
            {
                //Calculate vertex indices for the current quad
                uint topLeft = (uint)(z * (segments + 1) + x);
                uint topRight = topLeft + 1;
                uint bottomLeft = (uint)((z + 1) * (segments + 1) + x);
                uint bottomRight = bottomLeft + 1;

                //Triangle 1 (Top Left -> Bottom Left -> Top Right)
                //Winding order is Counter-Clockwise to face upwards (+Y)
                triangles[tIndex++] = new Triangle
                {
                    i0 = topLeft,
                    i1 = bottomLeft,
                    i2 = topRight
                };

                //Triangle 2 (Top Right -> Bottom Left -> Bottom Right)
                triangles[tIndex++] = new Triangle
                {
                    i0 = topRight,
                    i1 = bottomLeft,
                    i2 = bottomRight
                };
            }
        }

        return (new Mesh(vertices, triangles),(minHeight, maxHeight));
    }


}