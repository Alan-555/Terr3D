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

const vec3 sunRiseSetColour = vec3(0.67, 0.27, 0.11);


const float starsSize = 0.0095;
const float starDensity = 0.03;

const float starSpawnThreshold = 0.6;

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

float smooth_pulse(float x, float a, float b, float w, float k) {
    // 1. Prevent division by zero just in case w is perfectly equal to (b - a)
    float d = max((b - a - w) * 0.5, 0.00001);
    
    // 2. Normalize progress
    float t_left = clamp((x - a) / d, 0.0, 1.0);
    float t_right = clamp((b - x) / d, 0.0, 1.0);
    float t = min(t_left, t_right);
    
    // 3. Protect against log2(0) NaN explosions in the GPU hardware
    float t_safe = max(t, 0.00001);
    float inv_t_safe = max(1.0 - t, 0.00001);
    
    // 4. Apply the smoothing safely
    float tk = pow(t_safe, k);
    float inv_tk = pow(inv_t_safe, k);
    
    return tk / (tk + inv_tk);
}

void main() {
    mat3 skyMatrix = getRotationMatrix(sunDir);
    vec3 dir = normalize(viewDir);
    vec3 rotatedDir = dir * skyMatrix;
    vec3 dirNorm = (rotatedDir + 1) / 2.0;
    float dayValue = (sunDir.y + 1) / 2.0;
    float sim = dot(dir, sunDir);

    float colourBlend = 1 / (1 + exp(-(dirNorm.y - 0.5 + (2 * dayValue - 1) / 3.0) * 18.4));
    float redFactor = smooth_pulse(dayValue,0.0,1,0.175,1.8) / (1 / exp(sim) * (dayValue));
    //sun rise/set
    vec3 skyColourReal = mix(skyDayColour, sunRiseSetColour, clamp(redFactor, 0.0, 0.3));
    vec3 resColour = mix(skyNightColour, skyColourReal, colourBlend);


    if(abs(dirNorm.y - 0.5) < 0.01) {
        //resColour = vec3(1,0,0);
    }

    //sun
    if(sim > 0) {
        float sunIntensity = pow(sim, sunSize);
        float sunAuraIntensity = pow(sim, sunAuraSize);
        resColour = mix(resColour, sunAuraColour, sunAuraIntensity / max(sunIntensity, 0.7));
        resColour = mix(resColour, sunColour, sunIntensity);
    }
    vec3 moonDir = -sunDir;
    sim = dot(dir, moonDir);
    //stars
    if(dayValue < starSpawnThreshold) {
        float starIntensity = 1 - (dayValue / starSpawnThreshold);
        starIntensity = smoothstep(0.0, 1.0, starIntensity);
        vec3 pos = rotatedDir / starsSize;
        vec3 center = round(pos);
        float w = 1117;
        float hash = mod(dot(vec3(641, -113, 271), center), w);
        float threshold = w * starDensity;
        if(abs(hash) < threshold) {
            float dist = length(pos - center);
            float star = clamp(pow(clamp(0.5 - dist * dist, 0.0, 1.0) * 2, 14), 0.0, 1.0);
            resColour += star * starIntensity;
        }
    }
    FragColor = vec4(resColour, 1.0);
}
