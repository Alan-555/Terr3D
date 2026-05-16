#version 330 core
out vec4 FragColor;
in vec3 viewDir;


uniform vec3 sunDir;

//the dominant colours the sky should have
const vec3 skyDayColour = vec3(0.38, 0.52, 0.88);
const vec3 skyNightColour = vec3(0.0, 0.05, 0.21);

//sun settings
const vec3 sunColour = vec3(1.0, 0.98, 0.9);
const float sunSize = 500;
const vec3 sunAuraColour = vec3(1.0, 0.98, 0.9);
const float sunAuraSize = 100;

const vec3 sunRiseSetColour = vec3(0.67, 0.27, 0.11);

//star settings
const float starsSize = 0.0095;
const float starDensity = 0.03;

const float starSpawnThreshold = 0.6;

const float horizonThreshold = -0.25;

mat3 getRotationMatrix(vec3 inDir) {//TODO: port this horrible mess to the CPU
    vec3 up = vec3(0.0, 1.0, 0.0);
    vec3 v = cross(up, inDir);
    float s = length(v);
    float c = dot(up, inDir);

    //Rodrigues' rotation formula
    mat3 vx = mat3(0.0, v.z, -v.y, -v.z, 0.0, v.x, v.y, -v.x, 0.0);
    return mat3(1.0) + vx + vx * vx * ((1.0 - c) / (s * s));
}

float smooth_pulse(float x, float a, float b, float w, float k) {
    float d = max((b - a - w) * 0.5, 0.00001);
    
    float t_left = clamp((x - a) / d, 0.0, 1.0);
    float t_right = clamp((b - x) / d, 0.0, 1.0);
    float t = min(t_left, t_right);
    
    float t_safe = max(t, 0.00001);
    float inv_t_safe = max(1.0 - t, 0.00001);
    
    float tk = pow(t_safe, k);
    float inv_tk = pow(inv_t_safe, k);
    
    return tk / (tk + inv_tk);
}

void main() {
    vec3 viewDirNormalised = normalize(viewDir);
    vec3 rotatedDir = viewDirNormalised * getRotationMatrix(sunDir);
    //normalise to [0,1]
    rotatedDir = (rotatedDir + 1) / 2.0;

    /*if(viewDirNormalised.y < horizonThreshold){
        FragColor = vec4(0);
        return;
    }*/
    //normalise to [0,1]
    float dayValue = (sunDir.y + 1) / 2.0;

    //how close we are to the sun
    float sunSim = dot(viewDirNormalised, sunDir);

    //how red the sky is (dawn and dusk)
    float redFactor = smooth_pulse(dayValue,0.0,1,0.175,1.8) / (1 / exp(sunSim) * (dayValue));
    //blend the day colour with the red factor
    vec3 skyColour = mix(skyDayColour, sunRiseSetColour, clamp(redFactor, 0.0, 0.3));

    //blend night and day sky
    float colourBlend = 1 / (1 + exp(-(rotatedDir.y - 0.5 + (2 * dayValue - 1) / 3.0) * 18.4));
    vec3 resColour = mix(skyNightColour, skyColour, colourBlend);

    //debug day/night border
    /*if(abs(rotatedDir.y - 0.5) < 0.01) {
        resColour = vec3(1,0,0);
    }*/

    //sun
    if(sunSim > 0) {
        float sunIntensity = pow(sunSim, sunSize);
        float sunAuraIntensity = pow(sunSim, sunAuraSize);
        resColour = mix(resColour, sunAuraColour, sunAuraIntensity / max(sunIntensity, 0.7));
        resColour = mix(resColour, sunColour, sunIntensity);
    }
    //stars
    if(dayValue < starSpawnThreshold) {
        //thanks to https://github.com/n-yoda/unity-skybox-shaders/blob/master/Assets/SkyboxShaders/Skybox-StarrySky.shader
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
    /*if(viewDirNormalised.y <= 0){
        resColour = mix(resColour, vec3(0), 1.0 / horizonThreshold * max(viewDirNormalised.y, horizonThreshold));
    }*/

    FragColor = vec4(resColour, 1.0);
}
