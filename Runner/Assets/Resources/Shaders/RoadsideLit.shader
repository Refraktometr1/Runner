Shader "Runner/RoadsideLit"
{
    Properties
    {
        _Color ("Tint", Color) = (1,1,1,1)
        _MainTex ("Albedo", 2D) = "white" {}
        _Glossiness ("Smoothness", Range(0,1)) = 0.5
        _Metallic ("Metallic", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma target 3.0
        #pragma surface surf Standard vertex:bend addshadow noforwardadd
        #include "RoadBend.cginc"

        sampler2D _MainTex;
        fixed4 _Color;
        half _Glossiness, _Metallic;
        struct Input { float2 uv_MainTex; };

        void bend(inout appdata_full v)
        {
            v.vertex = BendRoadVertex(v.vertex);
        }

        void surf(Input input, inout SurfaceOutputStandard o)
        {
            o.Albedo = tex2D(_MainTex, input.uv_MainTex).rgb * _Color.rgb;
            o.Smoothness = _Glossiness;
            o.Metallic = _Metallic;
        }
        ENDCG
    }
}
