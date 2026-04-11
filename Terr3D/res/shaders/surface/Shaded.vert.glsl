#version 330 core
layout(location = 0) in vec3 Position;
layout(location = 1) in vec3 Normal;
layout(location = 2) in vec2 TextUV;

out vec3 localPos;
out vec3 worldPos;
out vec3 viewSpace;
out vec3 normal;
out vec2 uv;

uniform mat4 model;
uniform mat4 view;
uniform mat4 projection;

void main() {
    vec4 worldSpacePos = model * vec4(Position, 1.0);
    gl_Position = projection * view * worldSpacePos;
    localPos = Position;
    viewSpace = (view * worldSpacePos).xyz;
    normal = normalize(mat3(model) * Normal);
    worldPos = worldSpacePos.xyz;
    uv = TextUV;
    uv.y = -uv.y;
}