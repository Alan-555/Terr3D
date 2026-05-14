#version 330 core

// Output color
out vec4 FragColor;

// Input from the vertex shader
in vec2 TexCoord;

// The texture sampler
uniform sampler2D screenTexture;

void main()
{
    // Sample the texture at the given coordinates
    FragColor = vec4(vec3(texture(screenTexture, TexCoord).r), 1.0);
}