using OpenTK.Mathematics;
using Terr3D.Server.Shared;

namespace Terr3D.Server.Components;

public class Transform() : Component
{
    public Vector3 Position { get; set; } = new();
    public Quaternion Rotation { get; set;} = Quaternion.Identity;
    public Vector3 Scale { get; set;} = new(1,1,1);


    public Vector3 Euler
    {
        get => Rotation.ToEulerAngles();
        set => Rotation = Quaternion.FromEulerAngles(value);
    }


    public Matrix4 ModelMatrix => /*_cachedModelMatrix ??*/ ComputeModelMatrix();
    Matrix4? _cachedModelMatrix = null;

    public Matrix4 ComputeModelMatrix()
    {
        Matrix4 scale = Matrix4.CreateScale(Scale);
        Matrix4 rotation = Matrix4.CreateFromQuaternion(Rotation);
        Matrix4 translation = Matrix4.CreateTranslation(Position);

        //Call event
        Entity.Thinker.OnTransformUpdate();

        //cache matrix
        _cachedModelMatrix = scale * rotation * translation;
        return _cachedModelMatrix.Value;
    }



    public override string ToString() => $"{Position}";
}