using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;


public class DebugEntity : Entity
{
    
    CubeRenderer cubeRend;

    public DebugEntity(Scene scene, string name) : base(scene, name)
    {
        cubeRend = new();
        AddComponent(cubeRend);

        cubeRend.ShaderProgramID = ResourceManager.DebugShader;
        cubeRend.VaoID = ResourceManager.CubeVAO;
    }

    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);
        //Transform.Position += new Vector3(3f*dt,0,0);
    }
}