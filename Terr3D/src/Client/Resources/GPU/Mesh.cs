using System.Runtime.InteropServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace Terr3D.Client.Resources;

public class Mesh : GPU_Resource
{
    VertexColour[] vertices;
    public Triangle[] triangles;

    public int VBO;
    public int IBO;
    public Mesh(VertexColour[] data, Triangle[] tridata)
    {
        data.CopyTo(vertices = new VertexColour[data.Length], 0);
        tridata.CopyTo(triangles = new Triangle[tridata.Length], 0);


        VBO = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, VBO);
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * VertexColour.SizeInBytes, vertices, BufferUsageHint.DynamicDraw);
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);

        IBO = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, IBO);
        GL.BufferData(BufferTarget.ElementArrayBuffer, triangles.Length * 3 * sizeof(int), triangles, BufferUsageHint.StaticDraw);
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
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

[StructLayout(LayoutKind.Sequential)] public struct Triangle { public int i0, i1, i2; }