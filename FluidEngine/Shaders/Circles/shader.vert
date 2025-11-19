#version 330 core
layout (location = 0) in vec2 aPos; // Quad vertex position

void main()
{
    gl_Position = vec4(aPos, 0.0, 1.0); // Directly use quad vertex positions for clip space
}