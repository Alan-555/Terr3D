#version 330 core

out vec3 viewDir;
uniform mat4 invProjView;

void main() {
    float x = -1.0 + float((gl_VertexID & 1) << 2);
    float y = -1.0 + float((gl_VertexID & 2) << 1);
    
    vec4 pos = vec4(x, y, 1.0, 1.0);
    
    vec4 worldPos = invProjView * pos;
    viewDir = worldPos.xyz / worldPos.w;
    
    gl_Position = pos;
}