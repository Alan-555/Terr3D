using Terr3D.Client.Resources;

namespace Terr3D.Server.Components;


public class Renderer(int shader, Mesh mesh) : Component
{
    public int ShaderProgramID { get; set; } = shader;
    public Mesh mesh = mesh;
    public int TriangleCount => mesh.triangles.Length;
}