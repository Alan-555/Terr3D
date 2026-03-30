using OpenTK.Mathematics;

namespace Terr3D.Server.Components;

public class DebugRotate : Component
{
    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);

        Transform.Rotation = Quaternion.FromAxisAngle(Vector3.UnitY, dt) * Transform.Rotation;
    }
}