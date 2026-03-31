using OpenTK.Mathematics;
using Terr3D.Client;
using Terr3D.Server.Shared;

namespace Terr3D.Server.Components;

public class Camera : Component
{
    public float FOV = MathF.PI / 2;

    public Camera()
    {
        UpdateAspect(Screen.Instance.ClientSize.X / Screen.Instance.ClientSize.Y);
    }

    Matrix4 GetProjectionMatrix(float aspectRatio)
    {
        return Matrix4.CreatePerspectiveFieldOfView(FOV, aspectRatio, 0.1f, 100);
    }
    public void UpdateAspect(float aspect)
    {
        _cachedProjectionMatrix = GetProjectionMatrix(aspect);
    }

    public Matrix4 ViewMatrix => _cachedViewMatrix ?? ComputeViewMatrix();
    Matrix4? _cachedViewMatrix = null;

    public Matrix4 ProjectionMatrix => _cachedProjectionMatrix;
    Matrix4 _cachedProjectionMatrix;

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