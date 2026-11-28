#version 330 core

in vec4 vColor;             // interpolated between the vertices of the primitive
out vec4 FragColor;

void main()
{
    FragColor = vColor;     // the vertex-based color is used directly
}