#version 330 core
out vec4 FragColor;

uniform vec2 circleCenter; // Center of the circle (e.g., in screen coordinates or NDC)
uniform float circleRadius; // Radius of the circle (e.g., in screen pixels or NDC units)

void main()
{
    // Convert gl_FragCoord from pixel coordinates to a normalized range if circleCenter/Radius are NDC.
    // Or if circleCenter/Radius are in pixel coordinates, use gl_FragCoord directly.
    // Assuming circleCenter and circleRadius are in screen pixel coordinates for simplicity here.
    float dist = distance(gl_FragCoord.xy, circleCenter);

    if (dist < circleRadius)
    {
        FragColor = vec4(0.01f, 0.5f, 1.0f, 1.0f); // Orange color
    }
    else
    {
        discard;
    }
}