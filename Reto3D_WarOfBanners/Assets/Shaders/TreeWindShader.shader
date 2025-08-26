Shader "Custom/TreeWindShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _WindStrength ("Wind Strength", Float) = 0.1
        _WindSpeed ("Wind Speed", Float) = 1.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard vertex:vert

        sampler2D _MainTex;
        float _WindStrength;
        float _WindSpeed;

        struct Input
        {
            float2 uv_MainTex;
        };

        void vert(inout appdata_full v)
        {
            float wave = sin(_Time.y * _WindSpeed + v.vertex.x * 0.5 + v.vertex.z * 0.5);
            float factor = saturate(v.vertex.y); // mueve solo partes superiores
           v.vertex.z += cos(_Time.y * _WindSpeed + v.vertex.x * 0.5) * _WindStrength * factor * 0.5;


        }

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex);
            o.Albedo = c.rgb;
            o.Alpha = c.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
