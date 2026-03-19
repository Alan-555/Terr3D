using Terr3D.Client.Resources;

namespace Terr3D.Server.Components;

public class Renderer : Component
{

    public Mesh mesh;

    public int ShaderProgramID { get; set; }
    public int TriangleCount => mesh.triangles.Length;

    
}