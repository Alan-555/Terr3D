using Terr3D.Client.Resources;

namespace Terr3D.Server.Components;

/// <summary>
/// Renders a mesh with the specified shader and optional material
/// </summary>
/// <param name="shader"></param>
/// <param name="mesh"></param>
public class Renderer(ShaderProgram shader, Mesh mesh) : Component
{
    public ShaderProgram ShaderProgram { get; set; } = shader;
    public Mesh mesh = mesh;
    public int TriangleCount => mesh.triangles.Length;

    public Material? material;

    public void ApplyMaterial()
    {
        if(material == null) return;

        material.SetUniforms(ShaderProgram);
    }
}