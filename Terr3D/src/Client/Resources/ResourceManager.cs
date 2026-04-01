using OpenTK.Graphics.OpenGL4;
using SixLabors.ImageSharp;
using Terr3D.Client.Resources.Utils;
using Terr3D.Utils;

namespace Terr3D.Client.Resources;

public record ShadersData(SurfaceShader shaded, SurfaceShader sky, SurfaceShader font, SurfaceShader volume);
public record MeshesData(Mesh majesticDragon, Mesh tea, Mesh bambang, Mesh quad, Mesh cube, Mesh skyQuad);
public record TexturesData(Texture moonTexture, Texture fontAtlas);

public static class ResourceManager
{

    const string rootPath = "res/";

    public static ShadersData Shaders { get; private set; }
    public static MeshesData Meshes { get; private set; }

    public static TexturesData Textures { get; private set; }



    public static void InitialiseGPUResources()
    {
        Diagnostics.Info("Loading and compiling shaders...");
        InitShaders();
        Diagnostics.Info("Loading and constructing meshes...");
        LoadMeshes();
        Diagnostics.Info("Loading textures...");
        LoadTextures();

    }

    static void InitShaders()
    {
        var shaded = ShaderLoader.LoadSurfaceShader("Shaded", CommonBehaviourFlags.TRANSFORM_TO_NDC | CommonBehaviourFlags.USE_SUN_DIR);
        var sky = ShaderLoader.LoadSurfaceShader("Sky", CommonBehaviourFlags.USE_SKY | CommonBehaviourFlags.USE_SUN_DIR | CommonBehaviourFlags.USE_INV_PROJ_VIEW);
        var font = ShaderLoader.LoadSurfaceShader("Font", CommonBehaviourFlags.USE_ORTHO_PROJ);
        var volume = ShaderLoader.LoadSurfaceShader("Volume", CommonBehaviourFlags.TRANSFORM_TO_NDC | CommonBehaviourFlags.USE_CAMERA_POS | CommonBehaviourFlags.USE_ALPHA_BLEND);
        Shaders = new(shaded: shaded, sky: sky, font: font, volume: volume);
    }

    static void LoadMeshes()
    {
        var dragon = MeshLoader.LoadFromObj("dragon");
        var tea = MeshLoader.LoadFromObj("tea");
        var bambang = MeshLoader.LoadFromObj("bambang");
        var quad = MeshLoader.LoadFromObj("quad");
        var cube = MeshLoader.LoadFromObj("cube");
        var skyQuad = MeshLoader.LoadFromObj("skyQuad");

        Meshes = new(majesticDragon: dragon, tea: tea, bambang: bambang, quad: quad, cube: cube, skyQuad: skyQuad);
    }

    static void LoadTextures()
    {
        var moonTexture = TextureLoader.LoadTexture("moon.jpg");
        var fontAtlas = TextureLoader.LoadTexture("fontAtlas.png");
        Textures = new(moonTexture: moonTexture, fontAtlas: fontAtlas);
    }

    private static class ShaderLoader
    {
        const string shaderPath = rootPath + "shaders/";

        public static SurfaceShader LoadSurfaceShader(string name, CommonBehaviourFlags flags)
        {
            var v = ReadShader("surface", $"{name}.vert");
            var f = ReadShader("surface", $"{name}.frag");
            return new(v, f, flags);
        }

        static Shader LoadShader(string path, string name, ShaderType shaderType)
        {
            var shaderContent = ReadShader(path, name);
            Shader shader = new(shaderType, shaderContent);
            return shader;
        }

        static string ReadShader(string path, string name)
        {
            var filePath = Path.Combine(shaderPath, path, name + ".glsl");
            return File.ReadAllText(filePath);
        }
    }

    private static class MeshLoader
    {
        const string modelPath = rootPath + "models/";

        public static Mesh LoadFromObj(string path)
        {
            var obj = ObjLoader.Load(Path.Combine(modelPath, path + ".obj"));
            return new(obj.Item1, obj.Item2);
        }
    }

    private static class TextureLoader
    {
        const string texturePath = rootPath + "textures/";

        public static Texture LoadTexture(string path)
        {
            var img = new Texture(Path.Combine(texturePath, path));
            return img;
        }
    }
}





