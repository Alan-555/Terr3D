using OpenTK.Graphics.OpenGL4;
using Terr3D.Client.Resources.Utils;
using Terr3D.Utils;
using YamlDotNet.Serialization;

namespace Terr3D.Client.Resources;

public record ShadersData(SurfaceShader shaded, SurfaceShader sky, SurfaceShader font, SurfaceShader volume, SurfaceShader flatColor);
public record MeshesData(Mesh majesticDragon, Mesh tea, Mesh bambang, Mesh quad, Mesh cube, Mesh skyQuad, Mesh tree, Mesh rock);
public record TexturesData(Texture fontAtlas, Texture emptyWhite, Texture tree);
public record ModelsData(ModelDefinition tree);


/// <summary>
/// Responsible for loading GPU assets (shaders, meshes and textures) and providing static access to them
/// </summary>
public static class ResourceManager
{

    const string rootPath = "res/";

#pragma warning disable CS8618
    public static ShadersData Shaders { get; private set; }
    public static MeshesData Meshes { get; private set; }
    public static TexturesData Textures { get; private set; }
    public static ModelsData Models { get; private set; }

#pragma warning restore CS8618



    /// <summary>
    /// Load all resources
    /// </summary>
    public static void InitialiseGPUResources()
    {
        Diagnostics.Info("Loading and compiling shaders...");
        InitShaders();
        Diagnostics.Info("Loading and constructing meshes...");
        LoadMeshes();
        Diagnostics.Info("Parsing model data...");
        LoadModels();
        Diagnostics.Info("Loading and uploading textures...");
        LoadTextures();

    }

    static void InitShaders()
    {
        var shaded = ShaderLoader.LoadSurfaceShader("Shaded", CommonBehaviourFlags.TRANSFORM_TO_NDC | CommonBehaviourFlags.USE_SUN_DIR | CommonBehaviourFlags.USE_CAMERA_POS | CommonBehaviourFlags.USE_DYNAMIC_LIGHTS);
        var sky = ShaderLoader.LoadSurfaceShader("Sky", CommonBehaviourFlags.USE_SKY | CommonBehaviourFlags.USE_SUN_DIR | CommonBehaviourFlags.USE_INV_PROJ_VIEW);
        var font = ShaderLoader.LoadSurfaceShader("Font", CommonBehaviourFlags.USE_ORTHO_PROJ);
        var volume = ShaderLoader.LoadSurfaceShader("Volume", CommonBehaviourFlags.TRANSFORM_TO_NDC | CommonBehaviourFlags.USE_CAMERA_POS | CommonBehaviourFlags.USE_ALPHA_BLEND);
        var flatColor = ShaderLoader.LoadSurfaceShader("FlatColor", CommonBehaviourFlags.TRANSFORM_TO_NDC | CommonBehaviourFlags.USE_WIREFRAME);
        Shaders = new(shaded: shaded, sky: sky, font: font, volume: volume, flatColor: flatColor);
    }

    static void LoadMeshes()
    {
        var dragon = MeshLoader.LoadFromObj("dragon");
        var tea = MeshLoader.LoadFromObj("tea");
        var bambang = MeshLoader.LoadFromObj("bambang");
        var quad = MeshLoader.LoadFromObj("quad");
        var cube = MeshLoader.LoadFromObj("cube");
        var skyQuad = MeshLoader.LoadFromObj("skyQuad");
        var tree = MeshLoader.LoadFromObj("tree");
        var rock = MeshLoader.LoadFromObj("stone");

        Meshes = new(majesticDragon: dragon, tea: tea, bambang: bambang, quad: quad, cube: cube, skyQuad: skyQuad, tree: tree, rock: rock);
    }

    static void LoadTextures()
    {
        var fontAtlas = TextureLoader.LoadTexture("fontAtlas.png");
        var emptyWhite = TextureLoader.LoadTexture("emptyWhite.png");
        var tree = TextureLoader.LoadTexture("tree.png");
        Textures = new(fontAtlas: fontAtlas, emptyWhite: emptyWhite, tree: tree);
    }

    static void LoadModels()
    {
        var tree = ModelParser.ParseModelDefinition("tree");
        Models = new(tree: tree);
    }

    private static class ShaderLoader
    {
        const string shaderPath = rootPath + "shaders/";

        /// <summary>
        /// Loads a surface shader. Specify a name and both <code>.vert.glsl   .frag.glsl</code> are appended automatically
        /// </summary>
        /// <param name="name">The name of the shader in the FS</param>
        /// <param name="flags"></param>
        /// <returns>The surface shader, ready to use</returns>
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
        const string modelPath = rootPath + "meshes/";
        /// <summary>
        /// Loads a mesh from a .obj file
        /// </summary>
        /// <param name="path">The path to the model</param>
        /// <returns>The Mesh</returns>
        public static Mesh LoadFromObj(string path)
        {
            var obj = ObjLoader.Load(Path.Combine(modelPath, path + ".obj"));
            return new(obj.Item1, obj.Item2);
        }
    }

    private static class TextureLoader
    {
        const string texturePath = rootPath + "textures/";
        /// <summary>
        /// Loads a texture
        /// </summary>
        /// <param name="path">The path to the image file</param>
        /// <returns>The texture</returns>
        public static Texture LoadTexture(string path)
        {
            var img = new Texture(Path.Combine(texturePath, path));
            return img;
        }
    }

    private static class ModelParser
    {
        static IDeserializer deserialiser = new DeserializerBuilder().Build();
        const string texturePath = rootPath + "models/";
        public static ModelDefinition ParseModelDefinition(string path)
        {
            var content = File.ReadAllText(Path.Combine(texturePath, $"{path}.t3m.yaml"));
            return deserialiser.Deserialize<ModelDefinition>(content);
        }
    }
}





