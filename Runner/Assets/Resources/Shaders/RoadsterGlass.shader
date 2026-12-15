Shader "Runner/RoadsterGlass"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct Overlay
            {
                float4 position : SV_POSITION;
                fixed4 color : COLOR;
            };

            Overlay vert(appdata_base v, fixed4 color : COLOR)
            {
                Overlay o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.color = color;
                return o;
            }

            fixed4 frag(Overlay i) : SV_Target { return i.color; }
            ENDCG
        }
    }
}
