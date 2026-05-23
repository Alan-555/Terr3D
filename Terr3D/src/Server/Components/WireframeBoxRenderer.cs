using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Shared;
using Terr3D.Utils;

namespace Terr3D.Server.Components;

/// <summary>
/// A debug component that renders a wireframe box tracking a specific target.
/// </summary>
public class WireframeBoxRenderer : Renderer, IUpdates
{
    public static Vector3 ColourCollider = new(0, 1, 0);
    public static Vector3 CloudPoison = new(1, 0, 0);

    public Vector3 Color = new(0, 1, 0);

    public ISupportsWireframe Target => _wireframeShape;
    private ISupportsWireframe _wireframeShape;

    public WireframeBoxRenderer(Vector3 colour) : base(ResourceManager.Shaders[ResRegistry.Shaders.FlatColor], ResourceManager.Meshes[ResRegistry.Meshes.Cube])
    {
        material = new FlatColourMaterial()
        {
            colour = colour
        };
        if(Entity is ISupportsWireframe e)
            _wireframeShape = e;
        else
        {
            Diagnostics.Error($"Adding {nameof(WireframeBoxRenderer)} to an entity that does not support this!");
            Destroy();
        }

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
                    _wireframeShape = w;
                }
            }
            Destroy();
            return;
        }
    }
}


public interface ISupportsWireframe
{
    public Vector3 GetPos();
    public Quaternion GetRot();
    public Vector3 GetScale();
}