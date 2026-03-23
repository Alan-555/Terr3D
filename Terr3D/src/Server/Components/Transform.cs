using OpenTK.Mathematics;
using Terr3D.Server.Shared;

namespace Terr3D.Server.Components;

public class Transform() : Component
{
    public Vector3 LocalPosition { get; set; } = new();
    public Quaternion LocalRotation { get; set;} = Quaternion.Identity;
    public Vector3 LocalScale { get; set;} = new(1,1,1);


    public Vector3 Euler
    {
        get => LocalRotation.ToEulerAngles();
        set => LocalRotation = Quaternion.FromEulerAngles(value);
    }


    public Matrix4 ModelMatrix => /*_cachedModelMatrix ??*/ ComputeModelMatrix();
    Matrix4? _cachedModelMatrix = null;

    public Matrix4 ComputeModelMatrix()
    {
        Matrix4 scale = Matrix4.CreateScale(LocalScale);
        Matrix4 rotation = Matrix4.CreateFromQuaternion(LocalRotation);
        Matrix4 translation = Matrix4.CreateTranslation(LocalPosition);

        //Call event
        Entity.Thinker.OnTransformUpdate();

        //cache matrix
        _cachedModelMatrix = scale * rotation * translation;
        return _cachedModelMatrix.Value;
    }



    public override string ToString() => $"{LocalPosition}";
}