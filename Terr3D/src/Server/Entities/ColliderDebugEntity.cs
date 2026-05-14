using OpenTK.Mathematics;
using Terr3D.Server.Components;
using Terr3D.Server.Shared;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;

/// <summary>
/// An entity that visualises a spatial volume (BoxCollider or Volume_AABB) using a wireframe renderer.
/// </summary>
public class DebugDrawWireframe : Entity
{
    private WireframeBoxRenderer _wireframe;

    public DebugDrawWireframe(Scene scene, string name, ISupportsWireframe target, bool isStatic) : base(scene, name, isStatic)
    {
        return;
        _wireframe = AddComponent<WireframeBoxRenderer>();
        _wireframe.SetTarget(target);
    }

    public void SetColor(Vector3 color)
    {
        _wireframe.Color = color;
    }
}