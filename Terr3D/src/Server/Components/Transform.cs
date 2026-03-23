using System.Runtime.CompilerServices;
using OpenTK.Mathematics;
using Terr3D.Server.Shared;

namespace Terr3D.Server.Components;

public class Transform() : Component
{
    public Transform? Parent { get; set; }
    public Vector3 LocalPosition
    {
        get => _localPos;
        set
        {
            SetDirty();
            _localPos = value;
        }
    }
    public Vector3 _localPos = new();
    public Quaternion LocalRotation
    {
        get => _localRot;
        set
        {
            SetDirty();
            _localRot = value;
        }
    }
    public Quaternion _localRot = Quaternion.Identity;
    public Vector3 LocalScale
    {
        get => _localScale;
        set
        {
            SetDirty();
            _localScale = value;
        }
    }
    public Vector3 _localScale = new(1, 1, 1);

    public Vector3 GlobalPosition
    {
        get
        {
            if (Parent == null) return LocalPosition;
            return GlobalModelMatrix.ExtractTranslation();
        }
        set
        {
            if (Parent == null)
            {
                LocalPosition = value;
                return;
            }

            Matrix4 parentGlobalInverse = Matrix4.Invert(Parent.GlobalModelMatrix);
            LocalPosition = Vector3.TransformPosition(value, parentGlobalInverse);
        }
    }

    public Quaternion GlobalRotation
    {
        get
        {
            if (Parent == null) return LocalRotation;
            return LocalRotation * Parent.GlobalRotation;
        }
        set
        {
            if (Parent == null)
            {
                LocalRotation = value;
                return;
            }
            Quaternion parentInverse = Quaternion.Invert(Parent.GlobalRotation);
            LocalRotation = value * parentInverse;
        }
    }

    public Vector3 GlobalScale
    {
        get
        {
            if (Parent == null) return LocalScale;

            Vector3 parentScale = Parent.GlobalScale;
            return new Vector3(LocalScale.X * parentScale.X, LocalScale.Y * parentScale.Y, LocalScale.Z * parentScale.Z);
        }
        set
        {
            if (Parent == null)
            {
                LocalScale = value;
                return;
            }

            Vector3 parentScale = Parent.GlobalScale;
            LocalScale = new Vector3(value.X / parentScale.X, value.Y / parentScale.Y, value.Z / parentScale.Z);
        }
    }


    public Vector3 Euler
    {
        get => LocalRotation.ToEulerAngles();
        set => LocalRotation = Quaternion.FromEulerAngles(value);
    }


    public Matrix4 LocalMatrix => _cachedLocalMatrix ?? ComputeLocalMatrix();
    public Matrix4 GlobalModelMatrix => (Parent?.GlobalModelMatrix ?? Matrix4.Identity) * LocalMatrix;
    Matrix4? _cachedLocalMatrix = null;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void SetDirty()
    {
        _cachedLocalMatrix = null;
        Entity.Thinker.OnTransformUpdate();
    }

    public Matrix4 ComputeLocalMatrix()
    {
        Matrix4 scale = Matrix4.CreateScale(LocalScale);
        Matrix4 rotation = Matrix4.CreateFromQuaternion(LocalRotation);
        Matrix4 translation = Matrix4.CreateTranslation(LocalPosition);

        //cache matrix
        _cachedLocalMatrix = scale * rotation * translation;
        return _cachedLocalMatrix.Value;
    }



    public override string ToString() => $"{LocalPosition}";
}