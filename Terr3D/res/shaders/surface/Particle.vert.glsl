#version 330 core
layout(location = 0) in vec3 Position;
layout(location = 1) in vec3 Normal;
layout(location = 2) in vec2 TextUV;

layout(location = 3) in vec3 iOffset;
layout(location = 4) in float iScale;
layout(location = 5) in float iAlpha;

out vec2 uv;
out float alpha;

uniform mat4 view;
uniform mat4 projection;

void main() {
    vec3 localPos = Position * vec3(iScale * 0.1, iScale, iScale * 0.1);
    vec3 worldPos = localPos + iOffset;

    gl_Position = projection * view * vec4(worldPos, 1.0);
    
    uv = TextUV;
    uv.y = -uv.y;
    alpha = iAlpha;
}
