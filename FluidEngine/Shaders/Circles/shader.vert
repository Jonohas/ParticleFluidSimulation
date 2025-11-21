#version 330 core
layout(location = 0) in vec2 aVertex;
layout(location = 1) in vec2 aOffset;

uniform vec2 u_screenSize;
uniform float u_particleRadius;

out vec2 v_localPos;

void main()
{
    v_localPos = aVertex;

    vec2 scaledVertex = vec2(
        aVertex.x * u_particleRadius / u_screenSize.x * 2.0,
        aVertex.y * u_particleRadius / u_screenSize.y * 2.0
    );

    vec2 worldPos = aOffset + scaledVertex;
    gl_Position = vec4(worldPos, 0.0, 1.0);
}
