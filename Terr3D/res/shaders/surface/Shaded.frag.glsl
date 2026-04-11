#version 330 core
in vec3 localPos;
in vec3 viewSpace;
in vec3 normal;
in vec3 worldPos;
in vec2 uv;

out vec4 FragColor;

uniform vec3 sunDir;
uniform vec3 camPos;

struct Material {
    vec3 diffuse;
    vec3 specular;
    float shininess;
    sampler2D albedo;
};
uniform Material material;

struct Light {
    vec4 pos;
    vec3 colour;
    float intensity;
};
uniform Light plrLight;

const vec3 sunColour = vec3(0.89, 0.81, 0.66);
const vec3 dayAmbientColour = vec3(0.15, 0.2, 0.22);
const vec3 nightAmbientColour = vec3(0.03, 0.05, 0.13);



vec3 ComputeColour(vec3 camDir, vec3 _lightColour, vec4 _lightPos, float _lightIntensity) {

    vec3 lightVec = _lightPos.xyz - worldPos * _lightPos.w;
    
    float distance = length(lightVec);
    vec3 lightDir = lightVec / distance; 

    float attenuation = 1;

    if(_lightPos.w != 0){
        attenuation = 1.0 / (distance * distance + 0.0001);
    }    

    float lightDot = max(0.0, dot(lightDir, normal));
    float diffuseDot = pow(lightDot, 1.5);
    vec3 diffuse = _lightColour * _lightIntensity * diffuseDot * material.diffuse;
    vec3 specular = vec3(0.0);

    if(lightDot > 0.0) {
        vec3 halfwayDir = normalize(lightDir + camDir);  
        float specW = pow(max(dot(normal, halfwayDir), 0.0), material.shininess); 
        specular = _lightColour * _lightIntensity * specW * material.specular * lightDot;
    }

    return (diffuse + specular) * attenuation;
}

vec3 ComputeColour(vec3 camDir, Light l) {
    return ComputeColour(camDir, l.colour, l.pos, l.intensity);
}


void main() {
    float dayValue = (sunDir.y + 1) / 2.0;
    vec3 camDir = normalize(camPos - worldPos);

    //dir lighting
    vec3 sunColour = ComputeColour(camDir, sunColour, vec4(sunDir, 0), 0.75) * dayValue;

    vec3 moonColour = ComputeColour(camDir, nightAmbientColour, vec4(-sunDir, 0), 0.75);

    //ambient lighting
    vec3 ambientColour = mix(nightAmbientColour, dayAmbientColour , dayValue) * (1 - dot(normal, vec3(1,0,0))* 0.1);

    //dynamic lighting
    vec3 dynamicLights = ComputeColour(camDir, plrLight);

    vec3 finalColour = (ambientColour + dynamicLights + sunColour  + moonColour ) * texture2D(material.albedo, uv).xyz;

    FragColor = vec4(finalColour, 0);
}