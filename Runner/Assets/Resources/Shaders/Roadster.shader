Shader "Runner/Roadster"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "DisableBatching"="True" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "VehicleBodyRoll.cginc"

            struct Interpolators
            {
                float4 position : SV_POSITION;
                half3 normal : TEXCOORD0;
                half3 eye : TEXCOORD1;
                half4 paint : COLOR;
            };

            Interpolators vert(appdata_full v)
            {
                // Wheel UV0 holds the local axle (Y, Z) in metres. Body and spare use (0, 0).
                float2 axle = v.texcoord.xy;
                if (axle.x > 0.0)
                {
                    // Cars travel along world +Z. Axle height is the rolling radius.
                    float angle = unity_ObjectToWorld._m23 / axle.x;
                    float s, c;
                    sincos(angle, s, c);
                    float2x2 roll = float2x2(c, -s, s, c);
                    v.vertex.yz = axle + mul(roll, v.vertex.yz - axle);
                    v.normal.yz = mul(roll, v.normal.yz);
                }
                else
                {
                    RollBody(v.vertex, v.normal);
                }

                Interpolators o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.normal = mul((float3x3)UNITY_MATRIX_IT_MV, v.normal);
                o.eye = -UnityObjectToViewPos(v.vertex);
                o.paint = v.color;
                return o;
            }

            half4 frag(Interpolators i) : SV_Target
            {
                // Vertex RGB includes baked contact shading. Alpha controls the finish.
                half3 n = normalize(i.normal);
                half3 view = normalize(i.eye);
                half gloss = i.paint.a;
                half3 key = half3(-0.46, 0.72, 0.52);
                half sun = dot(n, key);
                half facing = saturate(dot(n, view));
                half3 reflection = reflect(-view, n);

                half light = 0.52 + 0.34 * sun + 0.14 * n.y;
                light += 0.14 * smoothstep(0.04, 0.22, sun);
                half3 tint = lerp(half3(0.77, 0.73, 0.82), half3(1.10, 1.04, 0.98), light);
                half3 paint = i.paint.rgb * tint;
                half sky = smoothstep(0.22, 0.94, reflection.y);
                half rim = (1.0 - facing) * (1.0 - facing);
                half shine = saturate(dot(reflection, key));
                paint += gloss * (sky * half3(0.18, 0.22, 0.24) + 0.28 * rim);
                paint += gloss * (0.38 * pow(shine, 16.0) + 0.7 * smoothstep(0.97, 0.992, shine));
                paint += 0.19 * rim * saturate(n.y + 0.45);
                paint *= 0.84 + 0.16 * smoothstep(0.0, 0.19, facing);
                return half4(lerp(paint, i.paint.rgb, smoothstep(0.9, 1.0, gloss)), 1);
            }
            ENDCG
        }
    }
}
