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

    public CommonBehaviourFlags unifFlags = CommonBehaviourFlags.NONE;

    Dictionary<string, int> uniforms = new();

    public ShaderProgram(CommonBehaviourFlags flags, params Shader[] shaders)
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
                Diagnostics.Debug($"Shader[{_resHandle}] loaded uniform {name} with location of {loc}");
            }

        }
    }

    public void Use()
    {
        GL.UseProgram(this);
    }

    public void SetUniform<T>(string name, ref T value)
    {
        if(!uniforms.TryGetValue(name, out var location))
        {
            Diagnostics.Warn($"Setting unknown uniform {name} for ShaderProgram {_resHandle}");
        }
        switch (value)
        {
            case int v:
                GL.Uniform1(location, v);
                break;
            case float v:
                GL.Uniform1(location, v);
                break;
            case Vector2 v:
                GL.Uniform2(location, ref v);
                break;
            case Vector3 v:
                GL.Uniform3(location, ref v);
                break;
            case Vector4 v:
                GL.Uniform4(location, ref v);
                break;
            case Matrix4 v:
                GL.UniformMatrix4(location, false, ref v);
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
public enum CommonBehaviourFlags
{
    NONE = 0,
    /// <summary>
    /// Provides  model, view and projection matrices uniforms
    /// </summary>
    TRANSFORM_TO_NDC = 1,
    /// <summary>
    /// Reserved by the sky shader
    /// </summary>
    USE_SKY = 2,
    /// <summary>
    /// Should this use orthographic projection? Does not transform to world space, nor view space
    /// </summary>
    USE_ORTHO_PROJ = 4,
    /// <summary>
    /// Provides vec3 SunDir uniform
    /// </summary>
    USE_SUN_DIR = 8,
    /// <summary>
    /// Provides inverse of the view matrix
    /// </summary>
    USE_INV_PROJ_VIEW = 16,
    /// <summary>
    /// Provides vec3 camPos - the camera world position
    /// </summary>
    USE_CAMERA_POS = 32,
    /// <summary>
    /// Uses alpha blending
    /// </summary>
    USE_ALPHA_BLEND = 64,
}