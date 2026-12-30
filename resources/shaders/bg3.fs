#version 330

in vec2 fragTexCoord;
in vec4 fragColor;

uniform sampler2D texture0;
uniform vec4 colDiffuse;
uniform float zoom;
uniform float time; // Once I let users change the background shader this should be useful. Don't abuse this.
uniform vec2 cameraPosition;
uniform vec2 resolution;
uniform bool isLightMode;

out vec4 finalColour;

float CalculateLines(float lineStrength, float lineThickness)
{
    if (zoom < 1.0)
        return 0.0;

    vec2 worldPosition = vec2(
        cameraPosition.x + gl_FragCoord.x / zoom,
        cameraPosition.y - gl_FragCoord.y / zoom
    );

    vec2 cellCenter = floor(worldPosition / 8.0) * 8.0;
    vec2 dist = abs((worldPosition - 4.0) - cellCenter) / 4.0;
    if (dist.x > 1.0 - (lineThickness / 2.0) || dist.y > 1.0 - (lineThickness / 2.0))
        return lineStrength;

    return 0.0;
}

void main()
{
    vec4 colour = texture(texture0, fragTexCoord) * colDiffuse * fragColor;

    float lineStrength = isLightMode ? -0.025 : 0.1;
    float dots = CalculateLines(clamp(lineStrength * (zoom / 10.0), 0, lineStrength), 0.25 / zoom);
    colour.rgb += dots;

    finalColour = colour;
}
