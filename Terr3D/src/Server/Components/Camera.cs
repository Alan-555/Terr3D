using OpenTK.Mathematics;
using Terr3D.Client;
using Terr3D.Server.Shared;

namespace Terr3D.Server.Components;

public class Camera : Component
{
    public float FOV = MathF.PI / 2;


    public Camera()
    {
        UpdateAspect(EngineWindow.Instance.ClientSize.X, EngineWindow.Instance.ClientSize.Y);
    }

    Matrix4 GetProjectionMatrix(float aspectRatio)
    {
        return Matrix4.CreatePerspectiveFieldOfView(FOV, aspectRatio, 0.05f, 100);
    }
    Matrix4 GetOrthoProjectionMatrix(float x, float y)
    {
        return Matrix4.CreateOrthographicOffCenter(0, x, y, 0, 0.1f, 10f);
    }
    public void UpdateAspect(float x, float y)
    {
        _cachedProjectionMatrix = GetProjectionMatrix(x / y);
        _cachedOrthoProjectionMatrix = GetOrthoProjectionMatrix(x,y);
    }

    public Matrix4 ViewMatrix => _cachedViewMatrix ?? ComputeViewMatrix();
    Matrix4? _cachedViewMatrix = null;

    public Matrix4 ProjectionMatrix => _cachedProjectionMatrix;
    Matrix4 _cachedProjectionMatrix;

    public Matrix4 OrthoProjectionMatrix => _cachedOrthoProjectionMatrix;
    Matrix4 _cachedOrthoProjectionMatrix;

    Matrix4 ComputeViewMatrix()
    {
        _cachedViewMatrix = Transform.GlobalMatrix.Inverted();
        return _cachedViewMatrix.Value;
    }

    public override void OnEnable()
    {
        base.OnEnable();
        UpdateAspect(EngineWindow.Instance.ClientSize.X,EngineWindow.Instance.ClientSize.Y);
    }

    public override void OnTransformUpdate()
    {
         //invalidate projection matrix
        _cachedViewMatrix = null;
    }
}