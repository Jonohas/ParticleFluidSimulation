#version 330 core

in vec2 v_localPos;
uniform float u_particleRadius;

out vec4 FragColor;

void main()
{
    // Distance from center
    float dist = length(v_localPos * u_particleRadius);

    // Discard fragments outside the particle radius
    if (dist > u_particleRadius)
        discard;

    // Particle color
    FragColor = vec4(1.0, 1.0, 1.0, 1.0); // white
}
