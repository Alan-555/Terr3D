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

    public WireframeBoxRenderer() : base(ResourceManager.Shaders[ResRegistry.Shaders.FlatColor], ResourceManager.Meshes[ResRegistry.Meshes.Cube])
    {
        material = new FlatColourMaterial();
    }

    public void SetTarget(ISupportsWireframe target)
    {
        _wireframeShape = target;

        Transform.Position = _wireframeShape.GetPos();
        Transform.Rotation = _wireframeShape.GetRot();
        Transform.Scale = _wireframeShape.GetScale();
    }

    public void OnUpdate(float dt)
    {
        // Set colour
        if (material is FlatColourMaterial flatColor)
        {
            flatColor.colour = Color;
        }

        if (Entity.IsStatic) return;

        if (_wireframeShape == null)
        {
            foreach (var c in Entity.components)
            {
                if (c is ISupportsWireframe w)
                {
                    SetTarget(w);
                }
            }
            Destroy();
            return;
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