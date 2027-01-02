#version 330

in vec2 fragTexCoord;
in vec4 fragColor;

uniform sampler2D texture0;
uniform vec4 colDiffuse;
uniform float time;

out vec4 finalColor;

const float CellSize = 8.0;

void main()
{
    vec4 colour = texture(texture0, fragTexCoord) * colDiffuse * fragColor;

    float stripe = floor((gl_FragCoord.x + gl_FragCoord.y + time * 20.0) / CellSize);
    if (mod(stripe, 2.0) < 1.0)
        colour.a = 0.0;

    finalColor = colour;
}
