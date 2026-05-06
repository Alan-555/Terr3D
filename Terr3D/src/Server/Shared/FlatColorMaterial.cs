using OpenTK.Mathematics;
using Terr3D.Client.Resources;

namespace Terr3D.Server.Shared;

public class FlatColorMaterial : Material
{
    public Vector3 color = Vector3.One;

    public override void SetUniforms(ShaderProgram shader)
    {
        shader.SetUniform("color", ref color);
    }
}