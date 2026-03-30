#version 330 core
in vec3 vertexColor;
in vec3 localPos;
in vec3 viewSpace;
in vec3 normal;

out vec4 FragColor;

uniform vec3 sunDir;

vec3 dayAmbientColour = vec3(0.4, 0.52, 0.58);
vec3 nightAmbientColour = vec3(0.04, 0.11, 0.33);

void main() {
    float dayValue = (sunDir.y + 1) / 2.0;
    vec3 finalColor = vertexColor;

    //dir lighting
    float lightStrength = max(dot(sunDir, normal),0.1);

    //ambient lighting
    vec3 ambientColour = mix(nightAmbientColour, dayAmbientColour , dayValue);
    finalColor = mix(finalColor, ambientColour, 0.5);

    FragColor = vec4(finalColor * lightStrength, 1.0);
}