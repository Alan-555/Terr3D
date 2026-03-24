#version 330 core
out vec4 FragColor;
in vec3 viewDir;

uniform vec3 sunDir;

const vec3 skyDayColour = vec3(0.38, 0.52, 0.88);
const vec3 skyNightColour = vec3(0.0, 0.05, 0.21);

const vec3 sunColour = vec3(1.0, 0.98, 0.9);
const float sunSize = 500;
const vec3 sunAuraColour = vec3(1.0, 0.98, 0.9);
const float sunAuraSize = 100;

mat3 getRotationMatrix(vec3 v2) {
    vec3 v1 = vec3(0.0, 1.0, 0.0);
    vec3 v = cross(v1, v2);
    float s = length(v);
    float c = dot(v1, v2);

    // If vectors are nearly identical, return identity
    if(s < 0.0001)
        return mat3(1.0);

    mat3 vx = mat3(0.0, v.z, -v.y, -v.z, 0.0, v.x, v.y, -v.x, 0.0);

    // Rodrigues' rotation formula implementation
    return mat3(1.0) + vx + vx * vx * ((1.0 - c) / (s * s));
}

float rand(vec2 co) {
    return fract(sin(dot(co, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
    vec3 dir = normalize(viewDir);
    vec3 rotatedDir = dir * getRotationMatrix(sunDir);
    vec3 dirNorm = (rotatedDir + 1) / 2.0;
    float dayValue = (sunDir.y + 1) / 2.0;

    float colourBlend = 1 / (1 + exp(-(dirNorm.y-0.5+(2*dayValue-1)/3.0)*18.4));
    vec3 skyDayColourReal = mix(skyDayColour, vec3(1,0,0), 1/(-abs(cos(4*(dayValue-0.5))))+2);
    vec3 resColour = mix(skyNightColour, skyDayColourReal, colourBlend);
    if(abs(dirNorm.y - 0.5) < 0.01) {
        //resColour = vec3(1,0,0);ž
    }

    //sun
    float sim = dot(dir, sunDir);
    if(sim > 0) {
        float sunIntensity = pow(sim, sunSize);
        float sunAuraIntensity = pow(sim, sunAuraSize);
        resColour = mix(resColour, sunAuraColour, sunAuraIntensity / max(sunIntensity, 0.7));
        resColour = mix(resColour, sunColour, sunIntensity);
    }
    //stars
    if(dayValue < 0.4) {
        if(abs(rand(vec2(dir.x, dir.z))) < 0.01 ) {
            resColour = mix(resColour, vec3(1.0), 0.25);
        }
    }
    FragColor = vec4(resColour, 1.0);
}
