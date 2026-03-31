using Terr3D.Client.Resources;
using Terr3D.Server.Entities;

namespace Terr3D.Server.Components;

public class FontRenderer : Component
{

    const int LetterSize = 32; 


    string text="a";
    public void PrepareFrame()
    {
        CleanUp();
        var fontShader = ResourceManager.Shaders.font;
        var quadMesh = ResourceManager.Meshes.quad;
        int x = 0;
        
        foreach(char c in text)
        {
            EmptyEntity letterEntity = new(Entity.Onstage, $"Letter {c}");
            letterEntity.Transform.Position = (10,10,-5);
            letterEntity.Transform.Scale = new(LetterSize,LetterSize, 0);
            var r = letterEntity.AddRenderer(fontShader, quadMesh);
            r.material = new UntilShaderMaterial()
            {
                uvOffset = (0.5f,1),
                texture = ResourceManager.Textures.fontAtlas

            };
            x += LetterSize;
        }
    }

    void CleanUp()
    {
        if(Entity.Onstage.SceneRegistry.renderers.TryGetValue(ResourceManager.Shaders.font, out var val))
        {
            val.Clear();
        }
    }
}