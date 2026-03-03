#version 330 core

layout(location = 0) in vec3 aPosition;  
layout(location = 1) in vec4 aColor;     

uniform vec4 cameraPosition;
uniform mat4 mvp;

out vec4 vColor;


void correct(inout float value, float position)
{
    while(value > position + 1.0)
        value -= 2.0;
    while(value < position - 1.0)
        value += 2.0;
}

void main()
{
    vec3 position = aPosition;  
    vec4 camPos = cameraPosition * 0.1;
    
    position.z += cameraPosition.a;

    position.x += sin(position.z * 3.1413 * 5.0) * 0.01;
    position.y += cos(position.z * 3.1413 * 3.0) * 0.01;
   
    correct(position.x, camPos.x);
    correct(position.y, camPos.y);
    correct(position.z, camPos.z);

    gl_PointSize = (1.0 - abs(camPos.x - position.x)) *
                   (1.0 - abs(camPos.y - position.y)) *
                   (1.0 - abs(camPos.z - position.z)) * 10.0;

    position *= 10.0;
    gl_Position = mvp * vec4(position, 1.0);
    
    vColor = aColor;
}
