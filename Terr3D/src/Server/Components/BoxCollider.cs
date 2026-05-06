using OpenTK.Mathematics;
using Terr3D.Server.Shared;

namespace Terr3D.Server.Components;


public abstract class Collider(bool isStatic = false) : Component
{

    /// <summary>
    /// Whether this collider is static and managed by the Quadtree.
    /// </summary>
    public bool IsStatic { get; set; } = isStatic;

    /// <summary>
    /// Checks if this collider intersects with another BoxCollider.
    /// </summary>
    public abstract bool Intersects(BoxCollider other);

    /// <summary>
    /// Checks if this collider intersects with an axis-aligned bounding box.
    /// </summary>
    public abstract bool Intersects(Volume_AABB aabb);


    /// <summary>
    /// Checks if this collider intersects with an axis-aligned bounding box, ignoring the y component.
    /// </summary>
    public abstract bool IntersectsInfHeight(Volume_AABB aabb);

    /// <summary>
    /// Returns the non-rotated AABB that encompasses this rotated box.
    /// </summary>
    public abstract Volume_AABB GetAABB();

    /// <summary>
    /// Checks collision against an AABB and returns normal and depth for physics resolution.
    /// </summary>
    public abstract CollisionData Collide(Volume_AABB aabb);
}

/// <summary>
/// A rotated box collider (OBB) that supports collision detection using the Separating Axis Theorem
/// </summary>
public class BoxCollider(Vector3 halfExtents, Vector3 centerOffset, bool isStatic = false) : Collider(isStatic)
{
    public Vector3 HalfExtents = halfExtents;
    public Vector3 CenterOffset = centerOffset;

    /// <summary>
    /// The global center of the box collider.
    /// </summary>
    public Vector3 Center => Transform.Position + Vector3.Transform(CenterOffset, Transform.Rotation);


    public override Volume_AABB GetAABB()
    {
        // Get the global axes of the box
        Vector3 axisX = Transform.Right;
        Vector3 axisY = Transform.Up;
        Vector3 axisZ = -Transform.Forward;

        // Inflate the AABB by projecting local axes onto global axes
        Vector3 worldHalfExtents = new Vector3(
            MathF.Abs(axisX.X * HalfExtents.X) + MathF.Abs(axisY.X * HalfExtents.Y) + MathF.Abs(axisZ.X * HalfExtents.Z),
            MathF.Abs(axisX.Y * HalfExtents.X) + MathF.Abs(axisY.Y * HalfExtents.Y) + MathF.Abs(axisZ.Y * HalfExtents.Z),
            MathF.Abs(axisX.Z * HalfExtents.X) + MathF.Abs(axisY.Z * HalfExtents.Y) + MathF.Abs(axisZ.Z * HalfExtents.Z)
        );

        return new Volume_AABB(Center, worldHalfExtents);
    }


    public override bool Intersects(BoxCollider other)
    {
        //First check AABB
        if (!GetAABB().Intersects(other.GetAABB()))
            return false;

        //Now the complex SAT check
        return CheckSAT(other);
    }

    public override bool Intersects(Volume_AABB aabb)
    {
        //First check AABB
        if (!GetAABB().Intersects(aabb))
            return false;

        //Now the complex SAT check
        return CheckSAT(aabb);
    }

    public override bool IntersectsInfHeight(Volume_AABB aabb)
    {
        //augment the aabb with infinite height
        aabb = new(aabb.Position, aabb.HalfExtents with {Y = float.PositiveInfinity});
        return Intersects(aabb);
    }

    public override CollisionData Collide(Volume_AABB aabb)
    {
        // 1. Fast AABB check
        if (!GetAABB().Intersects(aabb))
            return new CollisionData { Intersects = false };

        // 2. Detailed SAT check
        Vector3[] axesA = [Transform.Right, Transform.Up, -Transform.Forward];
        Vector3[] axesB = [Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ];

        return PerformSATDetailed(aabb.Position, axesA, axesB, HalfExtents, aabb.HalfExtents);
    }

    private CollisionData PerformSATDetailed(Vector3 otherCenter, Vector3[] axesA, Vector3[] axesB, Vector3 halfA, Vector3 halfB)
    {
        Vector3 distance = otherCenter - Center;
        float minOverlap = float.MaxValue;
        Vector3 bestAxis = Vector3.Zero;

        // Collect all potential separating axes
        Span<Vector3> axesToCheck = stackalloc Vector3[15];
        axesA.AsSpan().CopyTo(axesToCheck[0..3]);
        axesB.AsSpan().CopyTo(axesToCheck[3..6]);

        int axisCount = 6;
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Vector3 axis = Vector3.Cross(axesA[i], axesB[j]);
                if (axis.LengthSquared > 1e-6f)
                {
                    axesToCheck[axisCount++] = axis.Normalized();
                }
            }
        }

        for (int i = 0; i < axisCount; i++)
        {
            Vector3 axis = axesToCheck[i];
            float rA = MathF.Abs(Vector3.Dot(axesA[0] * halfA.X, axis)) +
                       MathF.Abs(Vector3.Dot(axesA[1] * halfA.Y, axis)) +
                       MathF.Abs(Vector3.Dot(axesA[2] * halfA.Z, axis));

            float rB = MathF.Abs(Vector3.Dot(axesB[0] * halfB.X, axis)) +
                       MathF.Abs(Vector3.Dot(axesB[1] * halfB.Y, axis)) +
                       MathF.Abs(Vector3.Dot(axesB[2] * halfB.Z, axis));

            float d = MathF.Abs(Vector3.Dot(distance, axis));

            float overlap = (rA + rB) - d;
            if (overlap < 0)
                return new CollisionData { Intersects = false };

            if (overlap < minOverlap)
            {
                minOverlap = overlap;
                bestAxis = axis;
            }
        }

        // Ensure normal points from Center to otherCenter (out of the obstacle)
        if (Vector3.Dot(bestAxis, distance) < 0)
            bestAxis = -bestAxis;

        return new CollisionData
        {
            Intersects = true,
            Normal = bestAxis,
            Depth = minOverlap
        };
    }

    private bool CheckSAT(BoxCollider other)
    {
        Vector3[] axesA = [Transform.Right, Transform.Up, -Transform.Forward];
        Vector3[] axesB = [other.Transform.Right, other.Transform.Up, -other.Transform.Forward];

        return PerformSAT(other.Center, axesA, axesB, HalfExtents, other.HalfExtents);
    }

    private bool CheckSAT(Volume_AABB aabb)
    {
        Vector3[] axesA = [Transform.Right, Transform.Up, -Transform.Forward];
        Vector3[] axesB = [Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ];

        return PerformSAT(aabb.Position, axesA, axesB, HalfExtents, aabb.HalfExtents);
    }

    private bool PerformSAT(Vector3 otherCenter, Vector3[] axesA, Vector3[] axesB, Vector3 halfA, Vector3 halfB)
    {
        Vector3 distance = otherCenter - Center;

        // Check 15 axes: 3 from A, 3 from B, 9 cross products
        for (int i = 0; i < 3; i++) if (IsSeparatedOnAxis(axesA[i], axesA, axesB, halfA, halfB, distance)) return false;
        for (int i = 0; i < 3; i++) if (IsSeparatedOnAxis(axesB[i], axesA, axesB, halfA, halfB, distance)) return false;

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Vector3 axis = Vector3.Cross(axesA[i], axesB[j]);
                if (axis.LengthSquared < 1e-6f) continue;
                if (IsSeparatedOnAxis(axis.Normalized(), axesA, axesB, halfA, halfB, distance)) return false;
            }
        }

        return true;
    }

    private bool IsSeparatedOnAxis(Vector3 axis, Vector3[] axesA, Vector3[] axesB, Vector3 halfA, Vector3 halfB, Vector3 distance)
    {
        float rA = MathF.Abs(Vector3.Dot(axesA[0] * halfA.X, axis)) +
                   MathF.Abs(Vector3.Dot(axesA[1] * halfA.Y, axis)) +
                   MathF.Abs(Vector3.Dot(axesA[2] * halfA.Z, axis));

        float rB = MathF.Abs(Vector3.Dot(axesB[0] * halfB.X, axis)) +
                   MathF.Abs(Vector3.Dot(axesB[1] * halfB.Y, axis)) +
                   MathF.Abs(Vector3.Dot(axesB[2] * halfB.Z, axis));

        float d = MathF.Abs(Vector3.Dot(distance, axis));

        return d > rA + rB;
    }
}