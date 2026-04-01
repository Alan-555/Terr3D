using System.Text;
using OpenTK.Mathematics;
using Terr3D.Client;
using Terr3D.Client.Resources;
using Terr3D.Server.Entities;
using Terr3D.Server.World;

namespace Terr3D.Server.Components;

public class FontRenderer : Component
{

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

    readonly List<(int,string)> parts = new();


    public void RenderLabel(string text, int order)
    {
        parts.Add((order, text));
    }

    public IEnumerable<Renderer> PrepareFrame()
    {
        
        parts.Sort((x,y)=>x.Item1 - y.Item1);
        string _text = string.Join("\n\n",parts.Select(x=>x.Item2));
        //CleanUp();
        float x = 0;
        float y = 0;

        foreach (char c in _text.ToString())
        {
            if (c == '\n')
            {
                x = 10000; //dirty force skip (nobody has that large of a monitor, right???)
            }
            if (x + CharSize * 2 >= Screen.Instance.ClientSize.X)
            {
                x = 0;
                y += CharSize * Aspect + LineSpacing;
                if (c == '\n')
                    continue;

            }
            int charCode = c - ' ';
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
                model = Matrix4.CreateScale(letterScale.X, letterScale.Y, 0) * Matrix4.CreateTranslation(letterPos.X, letterPos.Y, -5)

            };
            yield return r;
            x += CharSize;
        }
        parts.Clear();
    }

    void CleanUp()
    {
        Entity.Onstage.SceneRegistry.canvasRenderers.Clear();
    }
}