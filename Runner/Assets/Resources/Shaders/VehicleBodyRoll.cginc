#ifndef RUNNER_VEHICLE_BODY_ROLL
#define RUNNER_VEHICLE_BODY_ROLL

// Cosine and sine are shared by the paint and windscreen renderers.
float2 _BodyRoll;

void RollBody(inout float4 vertex, inout float3 normal)
{
    if (_BodyRoll.y == 0.0)
        return;

    const float2 pivot = float2(0.0, 0.5);
    float2x2 roll = float2x2(_BodyRoll.x, -_BodyRoll.y, _BodyRoll.y, _BodyRoll.x);
    vertex.xy = pivot + mul(roll, vertex.xy - pivot);
    normal.xy = mul(roll, normal.xy);
}

#endif
