#version 330 core
out vec4 FragColor;
in vec3 viewDir;

uniform vec3 sunDir;

void main() {
    FragColor = vec4(1,0,0,1);
    return;
    float height = normalize(viewDir).y;
    
    vec3 skyColor = mix(vec3(0.4, 0.6, 0.9), vec3(0.1, 0.2, 0.5), max(height, 0.0));
    
    float sunFocus = dot(normalize(viewDir), normalize(sunDir));
    float sunGlow = pow(max(sunFocus, 0.0), 10.0);
    float sunDisk = pow(max(sunFocus, 0.0), 500.0);
    
    vec3 finalColor = skyColor + (sunGlow * 0.2) + (sunDisk * 1.0);
    
    FragColor = vec4(finalColor, 1.0);
}