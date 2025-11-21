#version 330 core

layout(location = 0) in vec2 aVertex;    // quad vertex (center first)
layout(location = 1) in vec2 aOffset;    // particle instance position

uniform float u_particleRadius;

out vec2 v_localPos;   // pass to fragment shader for circle mask

void main()
{
    // Pass the unscaled vertex coordinates for circle masking
    v_localPos = aVertex;

    // Scale the quad and move it to the particle's world position
    vec2 worldPos = aOffset + aVertex * u_particleRadius;

    gl_Position = vec4(worldPos, 0.0, 1.0);
}
