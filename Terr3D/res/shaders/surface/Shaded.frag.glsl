#version 330 core
//future use?
//in vec3 localPos;
//in vec3 viewSpace;
in vec3 normal;
in vec3 worldPos;
in vec2 uv;

out vec4 FragColor;

uniform vec3 sunDir;
uniform vec3 camPos;

struct Material {//TODO: replace with PBR?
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


//computes a colour for a dir or point light
vec3 ComputeColour(vec3 camDir, vec3 _lightColour, vec4 _lightPos, float _lightIntensity) {

    //calculates the direction to the light (w hack - turn it into a vector if it is a dir light)
    vec3 lightVec = _lightPos.xyz - worldPos * _lightPos.w;
    
    //distance to the light
    float distance = length(lightVec);

    //normalised lightVec
    vec3 lightDir = lightVec / distance; 

    //assume dir light
    float attenuation = 1;

    //if point, calculate the distance according to the inverse square law (I think???)
    if(_lightPos.w != 0){
        attenuation = 1.0 / (distance * distance + 0.0001);
    }    

    //cache the dot
    float lightDot = max(0.0, dot(lightDir, normal));

    //compute the diffuse
    vec3 diffuse = _lightColour * _lightIntensity * lightDot * material.diffuse;

    //assume no specular
    vec3 specular = vec3(0.0);

    //compute the specular if applicable
    if(lightDot > 0.0) {
        //Blinn-Phong
        vec3 halfwayDir = normalize(lightDir + camDir);  
        float specW = pow(max(dot(normal, halfwayDir), 0.0), material.shininess); 
        specular = _lightColour * _lightIntensity * specW * material.specular * lightDot;
    }
    //mix colours and attenuate
    return (diffuse + specular) * attenuation;
}
//helper that deconstructs the struct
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
    finalColour = finalColour * 0.0001 + texture2D(material.albedo, uv).xyz;
    FragColor = vec4(finalColour, 0);
}