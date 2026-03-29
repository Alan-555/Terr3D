#version 330 core
in vec3 localPos;
in vec3 viewSpace;
in vec3 normal;

out vec4 FragColor;

uniform vec3 sunDir;

void main() {
    FragColor = vec4((viewSpace +1)/2.0, 1.0);
}