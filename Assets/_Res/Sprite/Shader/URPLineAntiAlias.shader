Shader "Unlit/URPLineAntiAlias"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _AASmoothness ("AA Smoothness", Range(0.001,0.1)) = 0.02
    }
    SubShader
    {
        Tags 
        { 
            "RenderType"="Transparent" 
            "Queue"="Transparent"
            "RenderPipeline"="UniversalPipeline"
        }
        
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            
            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float edgeDistance : TEXCOORD1;
            };
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            float _AASmoothness;
            
            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color = IN.color;
                // 计算UV空间中到中心的距离，用于抗锯齿
                OUT.edgeDistance = abs(IN.uv.x - 0.5) * 2.0; // 假设UV沿线条宽度方向
                return OUT;
            }
            
            half4 frag (Varyings IN) : SV_Target
            {
                half4 col = tex2D(_MainTex, IN.uv) * IN.color * _Color;
                // 核心抗锯齿计算：在边缘处平滑地降低Alpha值
                float aa = 1.0 - smoothstep(1.0 - _AASmoothness, 1.0, IN.edgeDistance);
                col.a *= aa;
                return col;
            }
            ENDHLSL
        }
    }
}