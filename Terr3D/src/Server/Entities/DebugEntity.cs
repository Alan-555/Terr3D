using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;


public class DebugEntity : Entity
{
    Renderer renderer;
    bool doRotate = true;

    public DebugEntity(Scene scene, string name, Mesh mesh, bool doRotate = true) : base(scene, name)
    {
        this.doRotate = doRotate;

        renderer = AddComponent<Renderer>();
        renderer.mesh = mesh;
        renderer.ShaderProgramID = ResourceManager.Shaders.unlitFog;
    }
    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);
        if(doRotate)
            Transform.Rotation = Quaternion.FromAxisAngle(Vector3.UnitY, dt) * Transform.Rotation;
    }
}