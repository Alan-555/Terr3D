#version 330 core
in vec3 vertexColor;
in vec3 localPos;
in vec3 viewSpace;

out vec4 FragColor;

void main() {
    float dist = -viewSpace.z;

    float density = 0.05f;
    vec3 fogColor = vec3(0.2, 0.3, 0.3);
    float fogFactor = 1.0 - exp(-density * dist);

    float freq = 5.0;
    vec3 rainbow = sin(localPos * freq) * 0.5 + 0.5;

    vec3 finalColor = mix(rainbow, vertexColor, 0.5);
    finalColor = mix(finalColor, fogColor, fogFactor);

    FragColor = vec4(finalColor, 1.0);
}