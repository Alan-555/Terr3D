#version 330 core
out vec4 FragColor;

uniform sampler2D text;

in vec2 uv;

void main() {
    float depth = texture(text, uv).r;
    float n = 0.05; // Near plane
    float f = 256.0; // Far plane
    
    // Convert non-linear depth [0, 1] to linear visualization [~0, 1]
    float linDepth = (2.0 * n) / (f + n - depth * (f - n));
    
    FragColor = vec4(vec3(linDepth), 1.0);
}