using OpenTK.Mathematics;
using static System.Globalization.CultureInfo;

namespace Terr3D.Client.Resources.Utils;

public static class ObjLoader
{
    public static (Vertex[], Triangle[]) Load(string filename)
    {
        var lines = File.ReadAllLines(filename);
        
        // Temporary lists for raw OBJ data
        List<Vector3> tempPositions = new();
        List<Vector3> tempColours = new();
        List<Vector2> tempUVs = new();
        List<Vector3> tempNormals = new();

        // Final OpenGL-ready buffers
        List<Vertex> vertices = new();
        List<Triangle> triangles = new();
        
        
        Dictionary<string, uint> vertexCache = new();

        foreach (var line in lines)
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) continue;

            //vertex
            if (parts[0] == "v")
            {
                if (float.TryParse(parts[1], InvariantCulture, out float x) && 
                    float.TryParse(parts[2], InvariantCulture, out float y) && 
                    float.TryParse(parts[3], InvariantCulture, out float z))
                {
                    tempPositions.Add(new Vector3(x, y, z));
                    
                    if (parts.Length == 7 &&
                        float.TryParse(parts[4], InvariantCulture, out float r) && 
                        float.TryParse(parts[5], InvariantCulture, out float g) && 
                        float.TryParse(parts[6], InvariantCulture, out float b))
                    {
                        tempColours.Add(new Vector3(r, g, b));
                    }
                    else
                    {
                        tempColours.Add(Vector3.One); // Default colour - white
                    }
                }
            }
            //Texture UVs
            else if (parts[0] == "vt")
            {
                if (float.TryParse(parts[1], InvariantCulture, out float u) && 
                    float.TryParse(parts[2], InvariantCulture, out float v))
                {
                    tempUVs.Add(new Vector2(u, v));
                }
            }
            //Normals
            else if (parts[0] == "vn")
            {
                if (float.TryParse(parts[1], InvariantCulture, out float x) && 
                    float.TryParse(parts[2], InvariantCulture, out float y) && 
                    float.TryParse(parts[3], InvariantCulture, out float z))
                {
                    tempNormals.Add(new Vector3(x, y, z));
                }
            }
            //Faces
            else if (parts[0] == "f") 
            {
                //Assuming triangulated faces
                if (parts.Length == 4) 
                {
                    uint[] faceIndices = new uint[3];

                    for (int i = 0; i < 3; i++)
                    {
                        string vertexDef = parts[i + 1];

                        // If we already built this exact vertex, reuse its index
                        if (vertexCache.TryGetValue(vertexDef, out uint existingIndex))
                        {
                            faceIndices[i] = existingIndex;
                        }
                        else
                        {
                            // Parse the v/vt/vn string
                            var indices = vertexDef.Split('/');
                            
                            // OBJ indices are 1-based, so subtract 1
                            int posIndex = int.Parse(indices[0]) - 1;
                            Vector3 pos = tempPositions[posIndex];
                            Vector3 col = tempColours[posIndex];
                            
                            Vector2 uv = Vector2.Zero;
                            if (indices.Length > 1 && !string.IsNullOrEmpty(indices[1]))
                            {
                                uv = tempUVs[int.Parse(indices[1]) - 1];
                            }

                            Vector3 normal = Vector3.Zero;
                            if (indices.Length > 2 && !string.IsNullOrEmpty(indices[2]))
                            {
                                normal = tempNormals[int.Parse(indices[2]) - 1];
                            }

                            // Create and store the new compiled vertex
                            Vertex newVert = new Vertex(pos, col, normal, uv);
                            vertices.Add(newVert);
                            
                            uint newIndex = (uint)(vertices.Count - 1);
                            faceIndices[i] = newIndex;
                            vertexCache[vertexDef] = newIndex; // Cache it for next time
                        }
                    }

                    triangles.Add(new Triangle() { i0 = faceIndices[0], i1 = faceIndices[1], i2 = faceIndices[2] });
                }
            }
        }
        return (vertices.ToArray(), triangles.ToArray());
    }
}