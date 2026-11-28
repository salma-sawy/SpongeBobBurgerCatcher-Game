#version 330 core

layout(location = 0) in vec2 aPosition;   // x, y
layout(location = 1) in vec4 aColor;      // r, g, b, a  (VERTEX COLOR)

uniform mat4 uModel;        // translation / rotation / scaling / reflection / shear
uniform mat4 uProjection;   // orthographic: game units -> clip space
uniform float uPointSize;   // pixel size for GL_POINTS (set per draw call)

out vec4 vColor;            // interpolated per pixel, read by the fragment shader

void main()
{
    // Every geometric transformation is applied HERE, on the GPU.
    // Matrices are uploaded without transpose, so this is the row-vector
    // order of OpenTK: v * model * projection.
    gl_Position = uProjection * uModel * vec4(aPosition, 0.0, 1.0);
    vColor = aColor;
    gl_PointSize = uPointSize;
}