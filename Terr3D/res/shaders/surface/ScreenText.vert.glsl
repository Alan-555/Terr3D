#version 330 core
layout(location = 0) in vec3 Position;
layout(location = 2) in vec2 TextUV;

out vec2 uv;

void main() {
    gl_Position = vec4(Position, 1.0) - vec4(0.5,0.5,0,0);
    uv = TextUV;
    uv.y = -uv.y;
}