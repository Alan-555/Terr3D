using Terr3D.Client.Resources;

namespace Terr3D.Server.Components;

public class ShaderInvoker : Component
{
    public int ShaderProgramID { get; set; }   
}

public class Renderer : ShaderInvoker
{
    public Mesh mesh;
    public int TriangleCount => mesh.triangles.Length;
}