using OpenTK.Mathematics;
using static System.Globalization.CultureInfo;

namespace Terr3D.Client.Resources.Utils;

public static class ObjLoader
{
    public static (Vertex[], Triangle[]) Load(string filename)
    {
        var lines = File.ReadAllLines(filename);
        List<Vertex> vertices = new List<Vertex>();
        List<Triangle> triangles = new List<Triangle>();
        foreach (var line in lines)
        {
            if (line.StartsWith("v "))
            {
                var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                Vector3 position = Vector3.Zero;
                Vector3 color = new Vector3(0, 0, 0);
                Vector3 normal = new(0,0,0);
                if (parts.Length >= 4)
                {
                    if (float.TryParse(parts[1], InvariantCulture, out float x) && float.TryParse(parts[2], InvariantCulture, out float y) && float.TryParse(parts[3], InvariantCulture, out float z))
                    {
                        position = new Vector3(x, y, z);
                    }
                    if (parts.Length == 7)
                        if (float.TryParse(parts[4], InvariantCulture, out float r) && float.TryParse(parts[5], InvariantCulture, out float g) && float.TryParse(parts[6], InvariantCulture, out float b))
                        {
                            color = new Vector3(r, g, b);
                        }
                    vertices.Add(new Vertex(position, color, normal));
                }
            }
            else if (line.StartsWith("f "))
            {
                var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 4)
                {
                    string s;
                    s = parts[1].Split('/')[0];
                    uint.TryParse(s, out uint i0);
                    s = parts[2].Split('/')[0];
                    uint.TryParse(s, out uint i1);
                    s = parts[3].Split('/')[0];
                    uint.TryParse(s, out uint i2);
                    triangles.Add(new Triangle() { i0 = i0 - 1, i1 = i1 - 1, i2 = i2 - 1 });
                }
            }
        }
        return (vertices.ToArray(), triangles.ToArray());
    }
}