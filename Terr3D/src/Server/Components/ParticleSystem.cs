using System.Runtime.InteropServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Shared;
using Terr3D.Utils;

namespace Terr3D.Server.Components;

public class ParticleSystem : Component, IUpdates
{
    private ParticleInstanceData[] _instances;
    private int _instanceVBO;
    private int _vao;
    private Mesh _baseMesh;
    private ShaderProgram _shader;
    private Texture _texture;

    private int _count;

    public ParticleSystem(int numParticles, Texture texture)
    {
        _count = numParticles;
        _instances = new ParticleInstanceData[numParticles];
        _baseMesh = ResourceManager.Meshes[ResRegistry.Meshes.Quad];
        _shader = ResourceManager.Shaders[ResRegistry.Shaders.Particle];
        _texture = texture;

        InitGPU();
        InitParticles();
    }

    private void InitGPU()
    {
        _vao = GL.GenVertexArray();
        GL.BindVertexArray(_vao);

        //bind the base mesh VBO
        GL.BindBuffer(BufferTarget.ArrayBuffer, _baseMesh.VBO);

        //particle pos
        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, Vertex.SizeInBytes, 0);

        //normal, practically not needed but technically it is
        GL.EnableVertexAttribArray(1);
        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, Vertex.SizeInBytes, Marshal.OffsetOf<Vertex>("Normal"));

        //text uv
        GL.EnableVertexAttribArray(2);
        GL.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, Vertex.SizeInBytes, Marshal.OffsetOf<Vertex>("TextUV"));

        //index buffer object of the mesh
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, _baseMesh.IBO);

        //instance VBO
        _instanceVBO = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _instanceVBO);
        GL.BufferData(BufferTarget.ArrayBuffer, _count * Marshal.SizeOf<ParticleInstanceData>(), IntPtr.Zero, BufferUsageHint.StreamDraw);

        //instance attrib
        //iOffset
        GL.EnableVertexAttribArray(3);
        GL.VertexAttribPointer(3, 3, VertexAttribPointerType.Float, false, Marshal.SizeOf<ParticleInstanceData>(), 0);
        GL.VertexAttribDivisor(3, 1);

        //iScale
        GL.EnableVertexAttribArray(4);
        GL.VertexAttribPointer(4, 1, VertexAttribPointerType.Float, false, Marshal.SizeOf<ParticleInstanceData>(), (IntPtr)Marshal.OffsetOf<ParticleInstanceData>("Scale"));
        GL.VertexAttribDivisor(4, 1);

        //iAlpha
        GL.EnableVertexAttribArray(5);
        GL.VertexAttribPointer(5, 1, VertexAttribPointerType.Float, false, Marshal.SizeOf<ParticleInstanceData>(), (IntPtr)Marshal.OffsetOf<ParticleInstanceData>("Alpha"));
        GL.VertexAttribDivisor(5, 1);

        GL.BindVertexArray(0);
    }

    private void InitParticles()
    {
        for (int i = 0; i < _count; i++)
        {
            ResetParticle(i, true);
        }
    }

    private void ResetParticle(int i, bool randomY = false)
    {
        float range = 100f;
        var cam = Entity.Onstage.SceneRegistry.CurrentCamera;
        if (cam == null) return;

        Vector3 camPos = cam.Transform.Position;

        _instances[i].Position = new Vector3(
            (float)Random.Shared.NextDouble() * range - range / 2f,
            randomY ? (float)Random.Shared.NextDouble() * 50f : 50f,
            (float)Random.Shared.NextDouble() * range - range / 2f
        ) + camPos;

        _instances[i].Scale = (float)Random.Shared.NextDouble() * 0.5f + 0.5f;
        _instances[i].Alpha = (float)Random.Shared.NextDouble() * 0.3f + 0.1f;
    }

    public void OnUpdate(float dt)
    {
        var cam = Entity.Onstage.SceneRegistry.CurrentCamera;
        Vector3 camPos = cam.Transform.Position;
        float range = 100f;

        for (int i = 0; i < _count; i++)
        {
            _instances[i].Position.Y -= 50f * dt;

            if (_instances[i].Position.Y < camPos.Y - 10f ||
                MathF.Abs(_instances[i].Position.X - camPos.X) > range / 2f ||
                MathF.Abs(_instances[i].Position.Z - camPos.Z) > range / 2f)
            {
                ResetParticle(i);
            }
        }
    }

    public void Render(ref Matrix4 view, ref Matrix4 projection)
    {
        if (!IsEnabled) return;

        _shader.Use();
        _shader.SetUniform("view", ref view);
        _shader.SetUniform("projection", ref projection);
        Texture tex = _texture;
        _shader.SetUniform("albedo", ref tex, 0);

        GL.BindVertexArray(_vao);

        //upload per-instance data
        GL.BindBuffer(BufferTarget.ArrayBuffer, _instanceVBO);
        GL.BufferSubData(BufferTarget.ArrayBuffer, IntPtr.Zero, _count * Marshal.SizeOf<ParticleInstanceData>(), _instances);

        GL.Disable(EnableCap.CullFace);
        GL.DepthMask(false);
        GL.Enable(EnableCap.Blend);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

        GL.DrawElementsInstanced(PrimitiveType.Triangles, _baseMesh.triangles.Length * 3, DrawElementsType.UnsignedInt, IntPtr.Zero, _count);

        GL.DepthMask(true);
        GL.Enable(EnableCap.CullFace);
        GL.Disable(EnableCap.Blend);
        GL.BindVertexArray(0);
    }

    public override void OnDestroyed()
    {
        GL.DeleteBuffer(_instanceVBO);
        GL.DeleteVertexArray(_vao);
    }
}


[StructLayout(LayoutKind.Sequential)]
public struct ParticleInstanceData
{
    public Vector3 Position;
    public float Scale;
    public float Alpha;
}