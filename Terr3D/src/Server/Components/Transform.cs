using OpenTK.Mathematics;
using Terr3D.Server.Shared;

namespace Terr3D.Server.Components;

public class Transform() : Component
{
    public Transform? Parent { get; set; }
    public Vector3 LocalPosition { get; set; } = new();
    public Quaternion LocalRotation { get; set; } = Quaternion.Identity;
    public Vector3 LocalScale { get; set; } = new(1, 1, 1);

    public Vector3 Position
    {
        get
        {
            if (Parent == null) return LocalPosition;
            Vector3 scaledLocal = new Vector3(
                LocalPosition.X * Parent.Scale.X,
                LocalPosition.Y * Parent.Scale.Y,
                LocalPosition.Z * Parent.Scale.Z
            );
            return Parent.Position + (Parent.Rotation * scaledLocal);
        }
        set
        {
            if (Parent == null)
            {
                LocalPosition = value;
            }
            else
            {
                Vector3 offset = value - Parent.Position;
                offset = Quaternion.Invert(Parent.Rotation) * offset;
                LocalPosition = new Vector3(
                    offset.X / Parent.Scale.X,
                    offset.Y / Parent.Scale.Y,
                    offset.Z / Parent.Scale.Z
                );
            }
        }
    }

    public Quaternion Rotation
    {
        get => Parent == null ? LocalRotation : Parent.Rotation * LocalRotation;
        set => LocalRotation = Parent == null ? value : Quaternion.Invert(Parent.Rotation) * value;
    }

    public Vector3 Scale
    {
        get
        {
            if (Parent == null) return LocalScale;
            return new Vector3(
                Parent.Scale.X * LocalScale.X,
                Parent.Scale.Y * LocalScale.Y,
                Parent.Scale.Z * LocalScale.Z
            );
        }
        set
        {
            if (Parent == null)
            {
                LocalScale = value;
            }
            else
            {
                LocalScale = new Vector3(
                    value.X / Parent.Scale.X,
                    value.Y / Parent.Scale.Y,
                    value.Z / Parent.Scale.Z
                );
            }
        }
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