using OpenTK.Mathematics;
using Terr3D.Server.Shared;

namespace Terr3D.Server.Components;

public class Camera : Component
{


    public float FOV = MathF.PI / 2;

    public Matrix4 GetProjectionMatrix(float aspectRatio)
    {
        return Matrix4.CreatePerspectiveFieldOfView(FOV, aspectRatio, 0.1f, 100);
    }

    public Matrix4 ViewMatrix => /*_cachedViewMatrix ??*/ ComputeViewMatrix();
    Matrix4? _cachedViewMatrix = null;

    Matrix4 ComputeViewMatrix()
    {
        _cachedViewMatrix = Transform.GlobalMatrix.Inverted();
        return _cachedViewMatrix.Value;
    }

    public override void OnTransformUpdate()
    {
         //invalidate projection matrix
        _cachedViewMatrix = null;
    }
}