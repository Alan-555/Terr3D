#version 330 core

layout(location = 0) in vec3 aPosition;

out vec3 viewDir;
uniform mat4 invProjView;

void main() {    
    vec4 worldPos = invProjView * vec4(aPosition.xy, 1.0, 1.0);
    viewDir = worldPos.xyz / worldPos.w;
    gl_Position = vec4(aPosition.xy, 1.0, 1.0);
}