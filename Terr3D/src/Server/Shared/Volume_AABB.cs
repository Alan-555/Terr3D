using OpenTK.Mathematics;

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
}
