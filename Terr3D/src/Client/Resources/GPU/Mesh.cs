using System.Runtime.InteropServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace Terr3D.Client.Resources;

public class Mesh
{
    VertexColour[] vertices;
    public Triangle[] triangles;

    public VBO VBO;
    public IBO IBO;
    public VAO VAO;
    public Mesh(VertexColour[] data, Triangle[] tridata)
    {
        data.CopyTo(vertices = new VertexColour[data.Length], 0);
        tridata.CopyTo(triangles = new Triangle[tridata.Length], 0);


        VBO = new(vertices);
        IBO = new(triangles);
        VAO = new(VBO,IBO);
    }
}

public class VBO : GPU_Resource
{
    public VBO(VertexColour[] vertices)
    {
        _resHandle = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _resHandle);
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * VertexColour.SizeInBytes, vertices, BufferUsageHint.DynamicDraw);
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
    }

    public override void Dispose()
    {
        if(_resHandle!=0)
            GL.DeleteBuffer(this);
        base.Dispose();
    }
}

public class IBO : GPU_Resource
{
    public IBO(Triangle[] triangles)
    {
        _resHandle = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, this);
        GL.BufferData(BufferTarget.ElementArrayBuffer, triangles.Length * 3 * sizeof(int), triangles, BufferUsageHint.StaticDraw);
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
    }

    public override void Dispose()
    {
        if(_resHandle!=0)
            GL.DeleteBuffer(this);
        base.Dispose();
    }
}


public class VAO : GPU_Resource
{
    public VAO(VBO vbo, IBO ibo)
    {
        _resHandle = GL.GenVertexArray();
        GL.BindVertexArray(this);

        GL.BindBuffer(BufferTarget.ArrayBuffer, vbo); 

        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, VertexColour.SizeInBytes, 0);
        GL.EnableVertexAttribArray(0);

        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, VertexColour.SizeInBytes, 12);
        GL.EnableVertexAttribArray(1);

        GL.BindBuffer(BufferTarget.ElementArrayBuffer, ibo);

        GL.BindVertexArray(0);
    }

    public override void Dispose()
    {
        if(_resHandle!=0)
            GL.DeleteVertexArray(this);
        base.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public struct VertexColour
{
    public Vector3 Position;
    public Vector3 Colour;

    public VertexColour(Vector3 position, Vector3 colour)
    {
        Position = position;
        Colour = colour;
    }

    public static int SizeInBytes => Marshal.SizeOf<VertexColour>();
}

[StructLayout(LayoutKind.Sequential)] public struct Triangle { public uint i0, i1, i2; }