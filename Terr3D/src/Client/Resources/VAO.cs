using OpenTK.Graphics.OpenGL4;

namespace Terr3D.Client.Resources;

public class VAO : GPU_Resource
{
    public VAO(float[] vertices)
    {
        int vao = GL.GenVertexArray();
        GL.BindVertexArray(vao);

        _resHandle = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, this);

        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);

        
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);

        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        GL.BindVertexArray(0);

    }

    public override void Dispose()
    {
        base.Dispose();
        GL.DeleteBuffer(this);
    }
}