#version 330 core

layout(location = 0) in vec3 Position;
layout(location = 3) in vec2 TextUv;

uniform vec2 uvOffset;
uniform vec2 uvScale;
uniform mat4 projection;
uniform mat4 model;

out vec2 uv;

void main() {
    gl_Position = projection * model * vec4(Position.xy, 0, 1.0);
    vec2 centeredUV = (TextUv - 0.5) * uvScale + 0.5;
    uv = centeredUV + uvOffset;
}