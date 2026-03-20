using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;


public class DebugEntity : Entity
{
    Renderer renderer;

    public DebugEntity(Scene scene, string name, Mesh mesh) : base(scene, name)
    {
        renderer = AddComponent<Renderer>();

        renderer.mesh = mesh;
        renderer.ShaderProgramID = ResourceManager.DebugShader;
    }
    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);
        Transform.Rotation = Quaternion.FromAxisAngle(Vector3.UnitY, dt) * Transform.Rotation;
    }
}