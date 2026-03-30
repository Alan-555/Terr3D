using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using SixLabors.ImageSharp;
using Terr3D.Utils;

namespace Terr3D.Client.Resources;

public class Shader : GPU_Resource
{
    public Shader(ShaderType shaderType, string src)
    {
        _resHandle = GL.CreateShader(shaderType);
        GL.ShaderSource(this, src);
        GL.CompileShader(this);
        GL.GetShader(this, ShaderParameter.CompileStatus, out int vStatus);
        if (vStatus == 0)
        {
            string log = GL.GetShaderInfoLog(this);
            Diagnostics.Error($"SHADER ERROR: {log}");
            throw new Exception(log);
        }

    }

    public override void Dispose()
    {
        if (_resHandle != 0)
            GL.DeleteShader(this);
        base.Dispose();
    }
}

public class ShaderProgram : GPU_Resource
{

    public CommonUniformsFlags unifFlags = CommonUniformsFlags.NONE;

    Dictionary<string, int> uniforms = new();

    public ShaderProgram(CommonUniformsFlags flags, params Shader[] shaders)
    {
        unifFlags = flags;
        _resHandle = GL.CreateProgram();
        foreach (var sh in shaders)
        {
            GL.AttachShader(this, sh);
        }
        GL.LinkProgram(this);
        foreach (var sh in shaders)
        {
            GL.DetachShader(this, sh);
            sh.Dispose();
        }

        GL.GetProgram(this, GetProgramParameterName.LinkStatus, out int success);

        if (success == 0)
        {
            string log = GL.GetProgramInfoLog(this);
            Diagnostics.Error($"SHADER PROGRAM ERROR: {log}");
            throw new Exception(log);
        }

        LoadUniforms();
    }

    private void LoadUniforms()
    {
        GL.GetProgram(this, GetProgramParameterName.ActiveUniforms, out var numUniforms);
        for (int i = 0; i < numUniforms; i++)
        {
            GL.GetActiveUniform(this, i, 256, out _, out _, out _, out var name);
            int loc = GL.GetUniformLocation(this, name);
            if (loc != -1)
            {
                uniforms[name] = loc;
                Console.WriteLine($"Loaded uniform {name} with location of {loc}");
            }

        }
    }

    public void Use()
    {
        GL.UseProgram(this);
    }

    public void SetUniform<T>(string name, ref T value)
    {
        var location = uniforms[name];
        switch (value)
        {
            case int v:
                GL.Uniform1(location, v);
                break;
            case float v:
                GL.Uniform1(location, v);
                break;
            case Matrix4 v:
                GL.UniformMatrix4(location, false, ref v);
                break;
            case Vector3 v:
                GL.Uniform3(location, ref v);
                break;
            case Texture v:
                GL.ActiveTexture(TextureUnit.Texture0);
                GL.BindTexture(TextureTarget.Texture2D, v);
                GL.Uniform1(location, 0);
                break;
        }
    }

    public override void Dispose()
    {
        if (_resHandle != 0)
            GL.DeleteProgram(this);
        base.Dispose();
    }
}

[Flags]
public enum CommonUniformsFlags
{
    NONE = 0,
    TRANSFORM_TO_NDC = 1,
    USE_SKY = 2,
    USE_ORTHO_PROJ = 4,
    USE_SUN_DIR = 8,
    USE_INV_PROJ_VIEW = 16,
    USE_CAMERA_POS = 32,
    USE_BLEND = 64,
}