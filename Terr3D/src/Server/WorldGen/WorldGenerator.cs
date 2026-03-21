using OpenTK.Mathematics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using Terr3D.Client.Resources;
using Terr3D.Server.Entities;

namespace Terr3D.Server.WorldGen;

public class WorldGenerator
{


    public static Mesh GenerateTerrainMesh(WorldSpawn worldSpawn)
    {
        var terrainMesh = GeneratePlane(100, WorldSpawn.TerrainSize, new(0,1,0), (x, y) => worldSpawn.SampleHeight(new Vector2(x,y)), worldSpawn.Transform.Position);

        return terrainMesh;
    }

    public static Mesh GeneratePlane(int subdivisions, float size, Vector3 color, Func<float, float, float> GetHeight, Vector3 origin)
    {
        // Ensure we have at least 1 subdivision (1 quad = 2 triangles)
        int segments = Math.Max(1, subdivisions);

        // Vertices count is (segments + 1) ^ 2
        int vertexCount = (segments + 1) * (segments + 1);
        int triangleCount = segments * segments * 2;

        VertexColour[] vertices = new VertexColour[vertexCount];
        Triangle[] triangles = new Triangle[triangleCount];

        float halfSize = size * 0.5f;
        float step = size / segments;

        //Generate Vertices
        int vIndex = 0;
        for (int z = 0; z <= segments; z++)
        {
            for (int x = 0; x <= segments; x++)
            {
                float px = (x * step) - halfSize;
                float pz = (z * step) - halfSize;

                //Set the vertex position and color
                vertices[vIndex++] = new VertexColour(new Vector3(px, GetHeight(px, pz), pz), color);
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

        return new Mesh(vertices, triangles);
    }

    
}