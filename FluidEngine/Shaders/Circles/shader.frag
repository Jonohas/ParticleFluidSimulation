#version 330 core
in vec2 v_localPos;
uniform float u_particleRadius;

out vec4 FragColor;

void main()
{
    float dist = length(v_localPos * u_particleRadius);
    if (dist > u_particleRadius)
        discard;

    FragColor = vec4(0.01f, 0.5f, 1.0f, 1.0f);
}
