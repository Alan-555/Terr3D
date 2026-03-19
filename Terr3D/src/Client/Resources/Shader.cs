using OpenTK.Graphics.OpenGL4;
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
    public ShaderProgram(Shader[] shaders)
    {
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
    }

    public override void Dispose()
    {
        if (_resHandle != 0)
            GL.DeleteProgram(this);
        base.Dispose();
    }
}