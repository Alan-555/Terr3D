using OpenTK.Mathematics;
using Terr3D.Server.Components;
using Terr3D.Server.Shared;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;

/// <summary>
/// An entity that visualises a spatial volume (BoxCollider or Volume_AABB) using a wireframe renderer.
/// </summary>
public class ColliderDebugEntity : Entity
{
    private WireframeBoxRenderer _wireframe;

    public ColliderDebugEntity(Scene scene, string name, BoxCollider target) : base(scene, name)
    {
        _wireframe = AddComponent<WireframeBoxRenderer>();
        _wireframe.SetTarget(target);
    }

    public ColliderDebugEntity(Scene scene, string name, Func<Volume_AABB> aabbGetter) : base(scene, name)
    {
        _wireframe = AddComponent<WireframeBoxRenderer>();
        _wireframe.SetTarget(aabbGetter);
    }

    public void SetColor(Vector3 color)
    {
        _wireframe.Color = color;
    }
}