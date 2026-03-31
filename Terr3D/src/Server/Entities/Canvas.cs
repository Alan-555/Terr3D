using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;


public class Canvas : Entity
{
    public FontRenderer fontRenderer;

    public Canvas(Scene scene, string name) : base(scene, name)
    {
        fontRenderer = AddComponent<FontRenderer>();
    }
    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);
        fontRenderer.PrepareFrame();
    }
}