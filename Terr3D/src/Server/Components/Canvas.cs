using Terr3D.Client.Resources;
using Terr3D.Server.Entities;

namespace Terr3D.Server.Components;

public class Canvas : Component
{

    const int LetterSize = 32; 

    List<Entity> letters;

    string text="hello";
    public void PrepareFrame()
    {
        var fontShader = ResourceManager.Shaders.font;
        var quadMesh = ResourceManager.Meshes.quad;
        int x = 0;
        foreach(char c in text)
        {
            EmptyEntity letterEntity = new(Entity.Onstage, $"Letter {c}");
            letterEntity.Transform.Position = (x,0,1);
            var r = letterEntity.AddRenderer(fontShader, quadMesh);
            r.material = new UntilShaderMaterial()
            {
                uvOffset = (0,0)
            };

            x += LetterSize;
        }
    }

    void CleanUp()
    {
        letters.Clear();
    }
}