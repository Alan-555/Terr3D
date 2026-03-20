using OpenTK.Graphics.OpenGL4;
using Terr3D.Client.Resources.Utils;

namespace Terr3D.Client.Resources;

public static class ResourceManager
{
    public static SurfaceShader DebugShader;


    public static Mesh MajesticDragon;

    public static void InitialiseGPUResources()
    {
        DebugShader = new(
        // --- VERTEX SHADER ---
        @"#version 330 core
            layout (location = 0) in vec3 aPosition;
            layout (location = 1) in vec3 aColour;

            out vec3 vertexColor;

            uniform mat4 model;
            uniform mat4 view;
            uniform mat4 projection;

            void main() {
                gl_Position = projection * view * model * vec4(aPosition, 1.0);
                vertexColor = aColour;
            }",
            
        // --- FRAGMENT SHADER ---
        @"#version 330 core
            in vec3 vertexColor;

            out vec4 FragColor;

            void main() {
                FragColor = vec4(vertexColor, 1.0f); 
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

        var d = ObjLoader.Load("dragon.obj");
        MajesticDragon = new(d.Item1,d.Item2);

    }
}