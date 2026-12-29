#ifndef RUNNER_ROAD_BEND_INCLUDED
#define RUNNER_ROAD_BEND_INCLUDED

float _CurveStrength;

inline float4 BendRoadVertex(float4 vertex)
{
    // The camera looks along +Z. Leave the car and the next few metres flat.
    float worldZ = mul(unity_ObjectToWorld, vertex).z;
    float distance = max(0.0, worldZ - _WorldSpaceCameraPos.z - 24.0);
    float drop = _CurveStrength * distance * distance;
    // The same world-space drop applies to scaled, rotated and batched meshes.
    vertex.xyz -= mul((float3x3)unity_WorldToObject, float3(0, drop, 0));
    return vertex;
}

#endif
