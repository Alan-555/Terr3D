using OpenTK.Mathematics;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;


public class Canvas : Entity
{
    public FontRenderer FontRenderer {get; private set;}

    public Canvas(Scene scene, string name) : base(scene, name)
    {
        FontRenderer = AddComponent<FontRenderer>();
    }

    public void RenderLabel(string text, int order)
    {
        FontRenderer.RenderLabel(text, order);
    }
}