#version 330 core
in vec3 vertexColor;
in vec3 localPos;
in vec3 viewSpace;
in vec3 normal;

out vec4 FragColor;

uniform vec3 sunDir;

void main() {
    float dist = -viewSpace.z;

    float density = 0.05f;
    vec3 fogColor = vec3(0.2, 0.3, 0.3);
    float fogFactor = 1.0 - exp(-density * dist);

    float freq = 5.0;
    vec3 rainbow = sin(localPos * freq) * 0.5 + 0.5;

    vec3 finalColor = mix(rainbow, vertexColor, 1);
    finalColor = mix(finalColor, fogColor, fogFactor);

    //dir lighting
    float lightStrength = dot(sunDir, normal);


    FragColor = vec4(finalColor * lightStrength, 1.0);
}