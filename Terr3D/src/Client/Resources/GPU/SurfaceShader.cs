using OpenTK.Graphics.OpenGL4;

namespace Terr3D.Client.Resources;


public class SurfaceShader : ShaderProgram
{
    public SurfaceShader(string vertexSrc, string fragSrc, CommonUniformsFlags flags) : base(flags, new Shader(ShaderType.VertexShader, vertexSrc), new Shader(ShaderType.FragmentShader, fragSrc))
    {
    }
}