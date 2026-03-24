#version 330 core
out vec4 FragColor;
in vec3 viewDir;

uniform vec3 sunDir;

void main() {
    vec3 dir = normalize(viewDir);

    vec3 skyColor = vec3(dir.y,dir.y,dir.y);

    FragColor = vec4(skyColor, 1.0);
}