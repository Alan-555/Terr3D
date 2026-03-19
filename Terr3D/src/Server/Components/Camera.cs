using OpenTK.Mathematics;
using Terr3D.Server.Shared;

namespace Terr3D.Server.Components;

public class Camera : Component, IThinker
{

    public Matrix4 ProjectionMatrix => _cachedProjectionMatrix ?? ComputeProjectionMatrix();
    Matrix4? _cachedProjectionMatrix = null;

    Matrix4 ComputeProjectionMatrix()
    {
        _cachedProjectionMatrix = Transform.ModelMatrix.Inverted();
        return _cachedProjectionMatrix.Value;
    }

    void IThinker.OnTransformUpdate()
    {
         //invalidate projection matrix
        _cachedProjectionMatrix = null;
    }
}