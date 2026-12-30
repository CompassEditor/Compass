#version 330

in vec2 fragTexCoord;
in vec4 fragColor;

uniform sampler2D texture0;
uniform vec4 colDiffuse;
uniform float zoom;
uniform float time;
uniform vec2 cameraPosition;
uniform vec2 resolution;
uniform bool isLightMode;

out vec4 finalColour;

float noise(vec2 p) {
    vec2 p2 = mod(p, 10.0) / 10000.0;
    return sin(
        fract(
            sin(dot(p2, vec2(127.1, 311.7))) * 43758.5453123
        ) * 3.141592654
    );
}

float smoothNoise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);

    return mix(
        mix(noise(i), noise(i + vec2(1.0, 0.0)), u.x),
        mix(noise(i + vec2(0.0, 1.0)), noise(i + vec2(1.0, 1.0)), u.x),
        u.y
    );
}

float fbm(vec2 p) {
    float total = 0.0;
    float amplitude = 0.5;
    float frequency = 1.0;

    for (int i = 0; i < 2; i++) {
        total += amplitude * smoothNoise(p * frequency);
        frequency *= 2.0;
        amplitude *= 0.5;
    }

    return total;
}

const int CellDimensions = 32;

void main()
{
    vec4 colour = texture(texture0, fragTexCoord) * colDiffuse * fragColor;

    vec2 screenSpacePosition = cameraPosition + vec2(gl_FragCoord.x, -gl_FragCoord.y) / zoom;
    vec2 cellPosition = round(screenSpacePosition / CellDimensions) * CellDimensions;

    vec2 normDistToCell = abs(screenSpacePosition - cellPosition) / CellDimensions * 2.0;

    float scale = fbm(cellPosition / 202 + time);
    scale += fbm(cellPosition / 1200 - time);
    scale /= 2;

    if (zoom > 0.035)
    {
        if (normDistToCell.x < scale && normDistToCell.y < scale)
        {
            colour += clamp(0.03 / zoom, 0, 0.06);
            colour.b += clamp(0.008 / zoom, 0, 0.016);
        }
    } else {
        colour += scale * 0.03;
        colour.b += scale * 0.008;
    }

    finalColour = colour;
}
