#version 330 core
layout(location = 0) in vec3 Position;
layout(location = 2) in vec2 TextUV;

out vec2 uv;

void main() {
    gl_Position = vec4((Position.xy * 2.0 - 1.0) * 0.5, 0.0, 1.0);
    uv = TextUV * 0.5;
}