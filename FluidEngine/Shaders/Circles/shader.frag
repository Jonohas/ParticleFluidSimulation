#version 330 core
in vec2 v_localPos;
out vec4 FragColor;

void main()
{
    float dist = length(v_localPos);       // unit space; circle radius=1
    if (dist > 1.0)
        discard;

    FragColor = vec4(0.01f, 0.5f, 1.0f, 1.0f - dist * 0.5f); // optional fade
}