using OpenTK.Graphics.OpenGL4;
using Terr3D.Client.Resources.Utils;

namespace Terr3D.Client.Resources;

public static class ResourceManager
{
    public static SurfaceShader DebugShader;

    public static VAO CubeVAO;

    public static Mesh MajesticDragon;

    public static void InitialiseGPUResources()
    {
        DebugShader = new(
        @"#version 330 core
            layout (location = 0) in vec3 aPosition;

            uniform mat4 model;
            uniform mat4 view;
            uniform mat4 projection;

            void main() {
                gl_Position = projection * view * model * vec4(aPosition, 1.0);
            }",
        @"#version 330 core
            out vec4 FragColor;
            void main() {
                FragColor = vec4(1.0f, 0f, 0f, 1.0f);
            }"
        );

        float[] cubeVertices = {
    // Front face
    -0.5f, -0.5f,  0.5f, // Bottom Left
     0.5f, -0.5f,  0.5f, // Bottom Right
     0.5f,  0.5f,  0.5f, // Top Right
     0.5f,  0.5f,  0.5f, // Top Right
    -0.5f,  0.5f,  0.5f, // Top Left
    -0.5f, -0.5f,  0.5f, // Bottom Left

    // Back face
    -0.5f, -0.5f, -0.5f, // Bottom Left
     0.5f, -0.5f, -0.5f, // Bottom Right
     0.5f,  0.5f, -0.5f, // Top Right
     0.5f,  0.5f, -0.5f, // Top Right
    -0.5f,  0.5f, -0.5f, // Top Left
    -0.5f, -0.5f, -0.5f, // Bottom Left

    // Left face
    -0.5f,  0.5f,  0.5f, // Top Right
    -0.5f,  0.5f, -0.5f, // Top Left
    -0.5f, -0.5f, -0.5f, // Bottom Left
    -0.5f, -0.5f, -0.5f, // Bottom Left
    -0.5f, -0.5f,  0.5f, // Bottom Right
    -0.5f,  0.5f,  0.5f, // Top Right

    // Right face
     0.5f,  0.5f,  0.5f, // Top Left
     0.5f,  0.5f, -0.5f, // Top Right
     0.5f, -0.5f, -0.5f, // Bottom Right
     0.5f, -0.5f, -0.5f, // Bottom Right
     0.5f, -0.5f,  0.5f, // Bottom Left
     0.5f,  0.5f,  0.5f, // Top Left

    // Bottom face
    -0.5f, -0.5f, -0.5f, // Top Left
     0.5f, -0.5f, -0.5f, // Top Right
     0.5f, -0.5f,  0.5f, // Bottom Right
     0.5f, -0.5f,  0.5f, // Bottom Right
    -0.5f, -0.5f,  0.5f, // Bottom Left
    -0.5f, -0.5f, -0.5f, // Top Left

    // Top face
    -0.5f,  0.5f, -0.5f, // Bottom Left
     0.5f,  0.5f, -0.5f, // Bottom Right
     0.5f,  0.5f,  0.5f, // Top Right
     0.5f,  0.5f,  0.5f, // Top Right
    -0.5f,  0.5f,  0.5f, // Top Left
    -0.5f,  0.5f, -0.5f  // Bottom Left
};

        CubeVAO = new(cubeVertices);
        var d = ObjLoader.Load("dragon.obj");
        MajesticDragon = new(d.Item1,d.Item2);

    }
}