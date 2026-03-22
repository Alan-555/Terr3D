using OpenTK.Graphics.OpenGL4;
using Terr3D.Client.Resources.Utils;

namespace Terr3D.Client.Resources;

public static class ResourceManager
{
    public static SurfaceShader DebugShader;

    public static SurfaceShader UnlitShaderFog;


    public static Mesh MajesticDragon;
    public static Mesh Tea;

    public static Mesh Bambang;

    public static void InitialiseGPUResources()
    {
        DebugShader = new(
        // --- VERTEX SHADER ---
        @"#version 330 core
            layout (location = 0) in vec3 aPosition;
            layout (location = 1) in vec3 aColour;

            out vec3 vertexColor;
            out vec3 localPos;
            out vec3  viewSpace;

            uniform mat4 model;
            uniform mat4 view;
            uniform mat4 projection;

            void main() {
                gl_Position = projection * view * model * vec4(aPosition, 1.0);
                localPos = aPosition;
                viewSpace = (view * model * vec4(aPosition, 1.0)).xyz;
                vertexColor = aColour;
            }",
            
        // --- FRAGMENT SHADER ---
        @"#version 330 core
            in vec3 vertexColor;
            in vec3 localPos;
            in vec3 viewSpace;

            out vec4 FragColor;

            void main() {
                float dist = -viewSpace.z;

            float density = 0.1f;
            vec3 fogColor = vec3(0.2f, 0.3f, 0.3f); 
            float fogFactor = 1.0 - exp(-density * dist);

            float freq = 5.0;
            vec3 rainbow = sin(localPos * freq) * 0.5 + 0.5;

            vec3 finalColor = mix(rainbow, vertexColor, 0.5f);
            finalColor = mix(finalColor, fogColor, fogFactor);

            FragColor = vec4(finalColor, 1.0);
            }"
        );

        UnlitShaderFog = new(
        // --- VERTEX SHADER ---
        @"#version 330 core
            layout (location = 0) in vec3 aPosition;
            layout (location = 1) in vec3 aColour;

            out vec3 vertexColor;
            out vec3 localPos;
            out vec3  viewSpace;

            uniform mat4 model;
            uniform mat4 view;
            uniform mat4 projection;

            void main() {
                gl_Position = projection * view * model * vec4(aPosition, 1.0);
                localPos = aPosition;
                viewSpace = (view * model * vec4(aPosition, 1.0)).xyz;
                vertexColor = aColour;
            }",
            
        // --- FRAGMENT SHADER ---
        @"#version 330 core
            in vec3 vertexColor;
            in vec3 localPos;
            in vec3 viewSpace;

            out vec4 FragColor;

            void main() {
                float dist = -viewSpace.z;

            float density = 0.01f;
            vec3 fogColor = vec3(0.2f, 0.3f, 0.3f); 
            float fogFactor = 1.0 - exp(-density * dist);

            vec3 finalColor = mix(vertexColor, fogColor, fogFactor);

            FragColor = vec4(finalColor, 1.0);
            }"
        );


        var d = ObjLoader.Load("dragon.obj");
        MajesticDragon = new(d.Item1,d.Item2);

        var b = ObjLoader.Load("bambang.obj");
        Bambang = new(b.Item1,b.Item2);

        var tea = ObjLoader.Load("tea.obj");
        Tea = new(tea.Item1, tea.Item2);

    }

}