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
    
    private ISupportsWireframe _wireframeShape;

    public WireframeBoxRenderer() : base(ResourceManager.Shaders.flatColor, ResourceManager.Meshes.cube)
    {
        material = new FlatColorMaterial();
        IsUI = false;
        IsStatic = false; // Always dynamic as it tracks something
    }

    public void SetTarget(ISupportsWireframe target)
    {
        _wireframeShape = target;
    }

    public void OnUpdate(float dt)
    {
        // Set color
        if (material is FlatColorMaterial flatColor)
        {
            flatColor.color = Color;
        }

        Transform.Position = _wireframeShape.GetPos();
        Transform.Rotation = _wireframeShape.GetRot();
        Transform.Scale = _wireframeShape.GetScale();
    }
}


public interface ISupportsWireframe
{
    public Vector3 GetPos();
    public Quaternion GetRot();
    public Vector3 GetScale();
}