
using OpenTK.Mathematics;

namespace Terr3D.Client.Resources;

public abstract class Material
{
    public abstract void SetUniforms(ShaderProgram shader);
}

public class UntilShaderMaterial : Material
{
    public Vector2 uvOffset, uvScale;
    public Vector3 colour = Vector3.One;

    public required Texture texture;

    public override void SetUniforms(ShaderProgram shader)
    {
        shader.SetUniform("uvOffset", ref uvOffset);
        shader.SetUniform("colour", ref colour);
        shader.SetUniform("albedo",ref texture);
        shader.SetUniform("uvScale", ref uvScale);
    }
}