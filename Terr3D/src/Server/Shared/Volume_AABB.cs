using System.Runtime.CompilerServices;
using OpenTK.Mathematics;
using Terr3D.Server.Components;

namespace Terr3D.Server.Shared;

/// <summary>
/// Represents a rectangular volume
/// </summary>
public struct Volume_AABB
{
    public Vector3 Position;
    public Vector3 HalfExtents;

    public Vector3 MinPoint => Position - HalfExtents;
    public Vector3 MaxPoint => Position + HalfExtents;

    public Volume_AABB(Vector3 position, Vector3 halfExtents)
    {
        Position = position;
        HalfExtents = halfExtents;
    }

    public static Volume_AABB FromTwoPoints(Vector3 minPoint, Vector3 maxPoint)
    {
        var half = (maxPoint - minPoint) / 2f;
        var position = half + minPoint;
        return new(position, half);
    }

    public bool PointInVolumeInfHeight(Vector3 point)
    {
        return point.X >= MinPoint.X &&
               point.Z >= MinPoint.Z &&

               point.X <= MaxPoint.X &&
               point.Z <= MaxPoint.Z;

    }

    public bool PointInVolume(Vector3 point)
    {
        return point.X >= MinPoint.X &&
               point.Y >= MinPoint.Y &&
               point.Z >= MinPoint.Z &&

               point.X <= MaxPoint.X &&
               point.Y <= MaxPoint.Y &&
               point.Z <= MaxPoint.Z;
    }

    public bool Intersects(Volume_AABB other)
    {
        return Math.Abs(Position.X - other.Position.X) <= (HalfExtents.X + other.HalfExtents.X) &&
               Math.Abs(Position.Y - other.Position.Y) <= (HalfExtents.Y + other.HalfExtents.Y) &&
               Math.Abs(Position.Z - other.Position.Z) <= (HalfExtents.Z + other.HalfExtents.Z);
    }

    public bool IntersectsInfHeight(Volume_AABB other)
    {
        return Math.Abs(Position.X - other.Position.X) <= (HalfExtents.X + other.HalfExtents.X) &&
               Math.Abs(Position.Z - other.Position.Z) <= (HalfExtents.Z + other.HalfExtents.Z);
    }

    public override string ToString() => $"{Position}±{HalfExtents}";


    /// <summary>
    /// Determines whether a volume is a) fully in camera's frustum, b) partially or c) not at all
    /// </summary>
    /// <param name="camera">The camera</param>
    /// <param name="volume">The volume to test visibility for</param>
    /// <returns>The classification</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Visibility ClassifyVisibilityForFrustum(ref Matrix4 viewProj, Volume_AABB volume)
    {
        //Gribb-Hartmann method
        Vector4[] planes = new Vector4[6];

        //Left
        planes[0] = new Vector4(viewProj.M14 + viewProj.M11, viewProj.M24 + viewProj.M21, viewProj.M34 + viewProj.M31, viewProj.M44 + viewProj.M41).Normalized();
        //Right
        planes[1] = new Vector4(viewProj.M14 - viewProj.M11, viewProj.M24 - viewProj.M21, viewProj.M34 - viewProj.M31, viewProj.M44 - viewProj.M41).Normalized();
        //Bottom
        planes[2] = new Vector4(viewProj.M14 + viewProj.M12, viewProj.M24 + viewProj.M22, viewProj.M34 + viewProj.M32, viewProj.M44 + viewProj.M42).Normalized();
        //Top
        planes[3] = new Vector4(viewProj.M14 - viewProj.M12, viewProj.M24 - viewProj.M22, viewProj.M34 - viewProj.M32, viewProj.M44 - viewProj.M42).Normalized();
        //Near
        planes[4] = new Vector4(viewProj.M14 + viewProj.M13, viewProj.M24 + viewProj.M23, viewProj.M34 + viewProj.M33, viewProj.M44 + viewProj.M43).Normalized();
        //Far
        planes[5] = new Vector4(viewProj.M14 - viewProj.M13, viewProj.M24 - viewProj.M23, viewProj.M34 - viewProj.M33, viewProj.M44 - viewProj.M43).Normalized();


        //Assume full visibility
        Visibility result = Visibility.FULL;
        Vector3 min = volume.MinPoint;
        Vector3 max = volume.MaxPoint;

        //Check all planes
        for (int i = 0; i < 6; i++)
        {
            Vector4 plane = planes[i];
            Vector3 normal = plane.Xyz;

            Vector3 maxPoint;
            maxPoint.X = normal.X >= 0 ? max.X : min.X;
            maxPoint.Y = normal.Y >= 0 ? max.Y : min.Y;
            maxPoint.Z = normal.Z >= 0 ? max.Z : min.Z;

            Vector3 minPoint;
            minPoint.X = normal.X >= 0 ? min.X : max.X;
            minPoint.Y = normal.Y >= 0 ? min.Y : max.Y;
            minPoint.Z = normal.Z >= 0 ? min.Z : max.Z;

            if (Vector3.Dot(normal, maxPoint) + plane.W < 0)
            {
                return Visibility.NONE;
            }

            if (Vector3.Dot(normal, minPoint) + plane.W < 0)
            {
                result = Visibility.PARTIAL;
            }
        }

        return result;
    }
}

public enum Visibility
{
    FULL,
    PARTIAL,
    NONE
}