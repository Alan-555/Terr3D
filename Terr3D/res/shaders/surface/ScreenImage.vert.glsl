#version 330 core

// Input attributes from your VBO
layout (location = 0) in vec2 aPos;
layout (location = 2) in vec2 aTexCoord;

// Output to the fragment shader
out vec2 TexCoord;

void main()
{
    // Set the clip space position (z=0, w=1 for a 2D quad)
    gl_Position = vec4(aPos.x, aPos.y, 0.0, 1.0);
    
    // Pass the texture coordinate to the fragment shader
    TexCoord = aTexCoord;
}