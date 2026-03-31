
using OpenTK.Mathematics;

namespace Terr3D.Client.Resources;

public abstract class Material
{
    public abstract void SetUniforms(ShaderProgram shader);
}

public class UntilShaderMaterial : Material
{
    public Vector2 uvOffset;
    public Vector3 colour = Vector3.One;

    public override void SetUniforms(ShaderProgram shader)
    {
        shader.SetUniform("uvOffset", ref uvOffset);
        shader.SetUniform("colour", ref colour);
    }
}