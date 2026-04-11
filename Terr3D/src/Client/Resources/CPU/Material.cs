
using OpenTK.Mathematics;

namespace Terr3D.Client.Resources;

public abstract class Material
{
    public abstract void SetUniforms(ShaderProgram shader);
}

public class FontShaderMaterial : Material
{
    public Vector4 uvRect;
    public Vector3 colour = Vector3.One;

    public Matrix4 model;

    public required Texture texture;


    public override void SetUniforms(ShaderProgram shader)
    {
        shader.SetUniform("uvRect", ref uvRect);
        shader.SetUniform("model", ref model);
        shader.SetUniform("colour", ref colour);
        shader.SetUniform("albedo",ref texture);
    }
}


public class ShadedMaterial : Material
{

    public Vector3 diffuse, specular;
    public float shininess;

    public Texture albedo = ResourceManager.Textures.emptyWhite;

    public override void SetUniforms(ShaderProgram shader)
    {
        shader.SetUniform("material.diffuse", ref diffuse);
        shader.SetUniform("material.specular", ref specular);
        shader.SetUniform("material.shininess", ref shininess);
        shader.SetUniform("material.albedo", ref albedo);
    }
}