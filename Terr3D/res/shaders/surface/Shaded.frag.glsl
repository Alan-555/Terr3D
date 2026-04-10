#version 330 core
in vec3 vertexColor;
in vec3 localPos;
in vec3 viewSpace;
in vec3 normal;
in vec3 worldPos;

out vec4 FragColor;

uniform vec3 sunDir;
uniform vec3 camPos;

vec3 dayAmbientColour = vec3(0.4, 0.52, 0.58);
vec3 nightAmbientColour = vec3(0.04, 0.11, 0.33);

vec4 ComputeColour(vec3 camDir, vec3 _lightColour, vec4 _lightPos, float _lightIntensity) {

    vec3 lightDir = normalize(_lightPos - vec4(worldPos,1)).xyz;
    float lightDot = max(0.0, dot(lightDir, normal));

    vec4 resColour = vec4(_lightColour * _lightIntensity * lightDot, 1);
    if(lightDot > 0) {
        vec3 reflectDir = reflect(-lightDir, normal);
        float specular = max(0.0, dot(reflectDir, camDir));
        specular = pow(specular, 9);
        resColour += vec4(_lightColour * _lightIntensity * specular, 1);
    }

    return resColour;
}


void main() {
    float dayValue = (sunDir.y + 1) / 2.0;
    vec3 finalColor = vertexColor;

    //dir lighting
    float lightStrength = max(dot(sunDir, normal),0.1);

    //ambient lighting
    vec3 ambientColour = mix(nightAmbientColour, dayAmbientColour , dayValue);
    finalColor = mix(finalColor, ambientColour, 0.5);

    vec3 camDir = normalize(camPos - worldPos);
    finalColor += ComputeColour(camDir, vec3(0.0,1.0,0), vec4(0,2,0,1), 0.001).xyz;

    FragColor = vec4(finalColor * lightStrength, 1.0);
}