#version 330 core

layout(location = 0) in vec3 aPosition;

uniform vec2 uvOffset;
uniform mat4 projection;
uniform mat4 model;

out vec2 uv;

void main() {
    gl_Position =  projection * model * vec4(aPosition.xy, 0, 1.0);
    vec2 startOffset =  (projection * model * vec4(-1,-1, 0, 1.0)).xy;
    uv = gl_Position.xy - startOffset;
    uv.y = -uv.y;
    uv +=  uvOffset;
}