Shader "Runner/RoadsterGlass"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "VehicleBodyRoll.cginc"

            struct Overlay
            {
                float4 position : SV_POSITION;
                fixed4 color : COLOR;
            };

            Overlay vert(appdata_base v, fixed4 color : COLOR)
            {
                // The same mesh includes flat contact shadows at road height.
                if (v.vertex.y > 0.1)
                    RollBody(v.vertex, v.normal);

                Overlay o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.color = color;
                if (v.vertex.y <= 0.1) o.color.a *= 0.66;
                return o;
            }

            fixed4 frag(Overlay i) : SV_Target { return i.color; }
            ENDCG
        }
    }
}
