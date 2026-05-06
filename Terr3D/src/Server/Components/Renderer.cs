using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Shared;

namespace Terr3D.Server.Components;

/// <summary>
/// Renders a mesh with the specified shader and optional material
/// </summary>
/// <param name="shader"></param>
/// <param name="mesh"></param>
public class Renderer(ShaderProgram shader, Mesh mesh) : Component
{
    public ShaderProgram ShaderProgram { get; set; } = shader;
    public Mesh mesh = mesh;
    public int TriangleCount => mesh.triangles.Length;

    /// <summary>
    /// Whether this renderer is static and managed by the Quadtree.
    /// </summary>
    public bool IsStatic { get; set; } = false;

    /// <summary>
    /// Whether this renderer belongs to the UI overlay pass.
    /// </summary>
    public bool IsUI { get; set; } = false;

    /// <summary>
    /// The material applied to this renderer
    /// </summary>
    public Material? material;

    /// <summary>
    /// The static bounding box of this entity. Requires to be calculated prior!
    /// </summary>
    public Volume_AABB staticBoundingBox;

    /// <summary>
    /// What frame this entity was rendered on? Used to ensure that each renderer is drawn exactly once each frame
    /// </summary>
    public uint renderedOn = 1;

    /// <summary>
    /// Computes and caches the axis aligned bounding box. Supports all transformations
    /// </summary>
    public void ComputeStaticBB()
    {
        var modelMin = mesh.minPoint;
        var modelMax = mesh.maxPoint;

        //reconstruct all 8 corners
        Vector3[] corners =
        [
            new Vector3(modelMax.X, modelMax.Y, modelMax.Z),
            new Vector3(modelMax.X, modelMax.Y, modelMin.Z),
            new Vector3(modelMax.X, modelMin.Y, modelMax.Z),
            new Vector3(modelMax.X, modelMin.Y, modelMin.Z),
            new Vector3(modelMin.X, modelMax.Y, modelMax.Z),
            new Vector3(modelMin.X, modelMax.Y, modelMin.Z),
            new Vector3(modelMin.X, modelMin.Y, modelMax.Z),
            new Vector3(modelMin.X, modelMin.Y, modelMin.Z),
        ];

        //designate one point as the max and min
        Vector3 firstWorldPoint = (new Vector4(corners[0], 1) * Transform.GlobalMatrix).Xyz;
        Vector3 worldMin = firstWorldPoint;
        Vector3 worldMax = firstWorldPoint;

        //inflate using the rest
        for (int i = 1; i < 8; i++)
        {
            Vector3 pos = (new Vector4(corners[i], 1) * Transform.GlobalMatrix).Xyz;

            if (pos.X < worldMin.X)
                worldMin.X = pos.X;
            if (pos.Y < worldMin.Y)
                worldMin.Y = pos.Y;
            if (pos.Z < worldMin.Z)
                worldMin.Z = pos.Z;

            if (pos.X > worldMax.X)
                worldMax.X = pos.X;
            if (pos.Y > worldMax.Y)
                worldMax.Y = pos.Y;
            if (pos.Z > worldMax.Z)
                worldMax.Z = pos.Z;
        }

        staticBoundingBox = Volume_AABB.FromTwoPoints(worldMin, worldMax);
    }

    /// <summary>
    /// Applies a fresh paint to this object
    /// </summary>
    public void ApplyMaterial()
    {
        if (material == null) return;

        material.SetUniforms(ShaderProgram);
    }
}