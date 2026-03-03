#version 330 core
layout (location = 0) in vec3 aPosition;  // позиция вершины

uniform mat4 mvp;
uniform mat4 uModel;
uniform vec3 uColor;

out vec3 vColor;

void main()
{
    gl_Position = mvp * uModel  * vec4(aPosition, 1.0);
    vColor = uColor;
}