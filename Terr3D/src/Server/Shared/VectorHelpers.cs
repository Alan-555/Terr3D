using OpenTK.Mathematics;

namespace Terr3D.Server.Shared;

public static class VectorHelpers 
{

    public static Vector3 MoveTowards(this Vector3 pos, Vector3 target, float speed, float dt)
    {
        Vector3 toTarget = target - pos;
        float distance = toTarget.Length;

        float moveStep = speed * dt;

        if (distance <= moveStep || distance == 0f)
        {
            return target;
        }
        else
        {
            Vector3 direction = toTarget / distance;
            return pos + (direction * moveStep);
        }
    }
}