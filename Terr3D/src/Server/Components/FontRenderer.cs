using OpenTK.Mathematics;
using Terr3D.Client;
using Terr3D.Client.Resources;
using Terr3D.Server.Entities;

namespace Terr3D.Server.Components;

public class FontRenderer : Component
{

    const int LetterSize = 32;
    const float AtlasSize = 512;


    string text = "a";
    Vector2 scale = new(1);
    public void PrepareFrame()
    {
        CleanUp();
        var fontShader = ResourceManager.Shaders.font;
        var quadMesh = ResourceManager.Meshes.quad;
        int x = 0;
        int y = 0;

        foreach (char c in text)
        {
            EmptyEntity letterEntity = new(Entity.Onstage, $"Letter {c}");
            letterEntity.Transform.Position = (Screen.Instance.ClientSize.X / 2, Screen.Instance.ClientSize.Y / 2, -3);
            letterEntity.Transform.Scale = new(LetterSize*2, LetterSize*2, 0);
            var r = letterEntity.AddRenderer(fontShader, quadMesh);

            int charX = 1, charY = 15;

            float uMin = charX / AtlasSize;
            float vMin = charY / AtlasSize;
            float uMax = (charX + LetterSize) / AtlasSize;
            float vMax = (charY + LetterSize) / AtlasSize;

            r.material = new FontShaderMaterial()
            {
                uvRect = (0,0,1,1),
                texture = ResourceManager.Textures.fontAtlas

            };
            x += LetterSize;
        }
        //scale -= new Vector2(0.001f);
    }

    void CleanUp()
    {
        if (Entity.Onstage.SceneRegistry.renderers.TryGetValue(ResourceManager.Shaders.font, out var val))
        {
            val.Clear();
        }
    }
}