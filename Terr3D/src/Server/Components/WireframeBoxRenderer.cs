using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Shared;

namespace Terr3D.Server.Components;

/// <summary>
/// A debug component that renders a wireframe box tracking a specific target.
/// </summary>
public class WireframeBoxRenderer : Renderer, IUpdates
{
    public Vector3 Color = new(0, 1, 0);
    
    private Func<Vector3>? _posGetter;
    private Func<Quaternion>? _rotGetter;
    private Func<Vector3>? _scaleGetter;

    public WireframeBoxRenderer() : base(ResourceManager.Shaders.flatColor, ResourceManager.Meshes.cube)
    {
        material = new FlatColorMaterial();
        IsUI = false;
        IsStatic = false; // Always dynamic as it tracks something
    }

    /// <summary>
    /// Set the renderer to track a rotated BoxCollider
    /// </summary>
    public void SetTarget(BoxCollider target)
    {
        _posGetter = () => target.Center;
        _rotGetter = () => target.Transform.Rotation;
        _scaleGetter = () => target.HalfExtents * 2f;
    }

    /// <summary>
    /// Set the renderer to track an Axis-Aligned Bounding Box
    /// </summary>
    public void SetTarget(Func<Volume_AABB> aabbGetter)
    {
        _posGetter = () => aabbGetter().Position;
        _rotGetter = () => Quaternion.Identity;
        _scaleGetter = () => aabbGetter().HalfExtents * 2f;
    }

    public void OnUpdate(float dt)
    {
        if (_posGetter == null || _rotGetter == null || _scaleGetter == null) 
            return;

        // Sync with target via delegates
        Transform.Position = _posGetter();
        Transform.Rotation = _rotGetter();
        Transform.Scale = _scaleGetter();

        // Set color
        if (material is FlatColorMaterial flatColor)
        {
            flatColor.color = Color;
        }
    }
}
