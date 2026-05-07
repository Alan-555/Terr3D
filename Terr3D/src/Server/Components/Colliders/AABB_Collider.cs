using OpenTK.Mathematics;
using Terr3D.Server.Shared;

namespace Terr3D.Server.Components;


/// <summary>
/// An axis-aligned box collider (AABB) that supports collision detection
/// </summary>
public class AABB_Collider(Vector3 halfExtents, Vector3 centerOffset, bool isStatic = false) : Collider(isStatic), ISupportsWireframe
{
    private readonly Volume_AABB _baseAABB = new(centerOffset, halfExtents);

    public Volume_AABB AABB => _baseAABB with { Position = _baseAABB.Position + Transform.Position };

    public override CollisionData Collide(Volume_AABB aabb)
    {
        throw new NotImplementedException();
    }

    public override Volume_AABB GetAABB()
    {
        return AABB;
    }

    public override bool Intersects(BoxCollider other)
    {
        return other.Intersects(AABB);
    }

    public override bool Intersects(Volume_AABB aabb)
    {
        return aabb.Intersects(AABB);
    }

    public override bool IntersectsInfHeight(Volume_AABB aabb)
    {
        return aabb.IntersectsInfHeight(AABB);
    }



    public Vector3 GetPos()
    {
        return AABB.Position;
    }

    public Quaternion GetRot()
    {
        return Quaternion.Identity; //AABB do not rotate
    }

    public Vector3 GetScale()
    {
        return AABB.HalfExtents * 2;
    }
}