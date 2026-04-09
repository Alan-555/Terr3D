using System.Text;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using Terr3D.Client;
using Terr3D.Client.Resources;
using Terr3D.Server.Entities;
using Terr3D.Server.World;

namespace Terr3D.Server.Components;

/// <summary>
/// Class responsible for rendering text on the screen. Very inefficient
/// </summary>
public class FontRenderer : Component
{
//TODO: comment
    const int CharSize = 12;
    const int LineSpacing = 0;
    const int NumChars = 16;

    const float OffsetX = AtlasSize / NumChars;
    const float OffsetY = AtlasSize / NumChars - 0.5f;
    const float AtlasSize = 1024;

    const float ScaleX = OffsetX / AtlasSize * 0.3f;
    const float ScaleY = OffsetY / AtlasSize * 0.1f;

    const float Aspect = ScaleX / ScaleY;

    ShaderProgram fontShader = ResourceManager.Shaders.font;
    Mesh quad = ResourceManager.Meshes.quad;

    readonly List<(int, string)> parts = new();

    public bool DoShowConsole { get; set; }
    public string Console { get; set; } = "";

    public bool DrawDebug { get; set; } = true;

    public Vector3 Colour = Vector3.One;


    public void RenderLabel(string text, int order)
    {
        parts.Add((order, text));
    }



    public IEnumerable<Renderer> PrepareFrame()
    {
        if (DrawDebug)
        {
            parts.Sort((x, y) => x.Item1 - y.Item1);
            string _text = string.Join("\n\n", parts.Select(x => x.Item2));
            foreach (var r in RenderText(_text, 0, 0))
                yield return r;
        }
        if (DoShowConsole)
            foreach (var r in RenderText(Console + "_", 0, EngineWindow.Instance.ClientSize.Y - CharSize * Aspect - 10, false))
                yield return r;

    }


    IEnumerable<Renderer> RenderText(string text, float x, float y, bool flowDown = true)
    {
        foreach (char c in text)
        {
            if (c == '\n')
            {
                x = 10000; //dirty force skip (nobody has that large of a monitor, right???)
            }
            if (x + CharSize * 2 >= EngineWindow.Instance.ClientSize.X)
            {
                x = 0;
                float dir = flowDown ? 1 : -1;
                y += dir * (CharSize * Aspect + LineSpacing);
                if (c == '\n')
                    continue;

            }//32 - 126
            int charCode = c;
            if (charCode < 32 || charCode > 126)
                charCode = 127;
            charCode -= ' ';
            var letterPos = new Vector2(10 + x, 10 + y);
            var letterScale = new Vector2(CharSize, CharSize * Aspect);

            var r = new Renderer(fontShader, quad);

            float charX = charCode % NumChars, charY = charCode / NumChars;

            charX *= OffsetX;
            charY *= OffsetY;

            float uMin = charX / AtlasSize + ScaleX;
            float vMin = charY / AtlasSize + ScaleY;
            float uMax = (charX + OffsetX) / AtlasSize - ScaleX;
            float vMax = (charY + OffsetY) / AtlasSize - ScaleY;

            r.material = new FontShaderMaterial()
            {
                uvRect = (uMin, vMin, uMax, vMax),
                texture = ResourceManager.Textures.fontAtlas,
                model = Matrix4.CreateScale(letterScale.X, letterScale.Y, 0) * Matrix4.CreateTranslation(letterPos.X, letterPos.Y, -5),
                colour = Colour

            };
            yield return r;
            x += CharSize;
        }
        parts.Clear();
    }

}