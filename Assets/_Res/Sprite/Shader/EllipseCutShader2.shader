Shader "Custom/EllipseCutShader2"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _Color ("Base Color", Color) = (1,1,1,1)

        _EllipseCenter ("Ellipse Center (World XZ)", Vector) = (0, 0, 0, 0)
        _EllipseRadius ("Ellipse Radius", Vector) = (1, 1, 0, 0)
        _EllipseMul ("Ellipse Color Multiplier", Range(0,5)) = 2
        _TintDarken ("Tint Darken Multiplier", Range(0,1)) = 0.5
        [Toggle]_ShowEllipse ("Show Ellipse", Float) = 1

        _Fill ("Dissolve Fill Amount", Range(0,1)) = 1

        _Gloss ("Glossiness", Range(0,1)) = 0.6
        _SpecularColor ("Specular Color", Color) = (1,1,1,1)
        _FresnelPower ("Fresnel Power", Range(0,10)) = 3
        _InnerDarken ("Inner Darken", Range(0,1)) = 0.3
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _Color;
            float3 _EllipseCenter;
            float2 _EllipseRadius;
            float _EllipseMul;
            float _TintDarken;
            float _ShowEllipse;
            float _Fill;

            float _Gloss;
            float4 _SpecularColor;
            float _FresnelPower;
            float _InnerDarken;

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
            };

            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float3 viewDir : TEXCOORD2;
                float3 worldNormal : TEXCOORD3;
            };

            v2f vert(appdata v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                
                // 世界空间位置和法线
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldNormal = normalize(mul(float4(v.normal, 0.0), unity_WorldToObject).xyz);
                
                // 视图方向
                o.viewDir = normalize(_WorldSpaceCameraPos - o.worldPos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target {
                float4 baseCol = tex2D(_MainTex, i.uv) * _Color;

                // 在世界XZ平面计算椭圆（确保水平）
                float2 worldXZ = i.worldPos.xz - _EllipseCenter.xz;
                
                // 椭圆计算（在世界XZ平面）
                float nx = worldXZ.x / _EllipseRadius.x;
                float ny = worldXZ.y / _EllipseRadius.y;
                float edgeY = sqrt(saturate(1 - nx * nx)) * _EllipseRadius.y;
                bool insideEllipse = (nx * nx + ny * ny) <= 1.0;
                bool belowEllipse = worldXZ.y <= -edgeY;

                // fill 消融 - 在世界Y轴方向
                float fillHeight = lerp(-_EllipseRadius.y, _EllipseRadius.y, _Fill);
                float dissolveMask = step(worldXZ.y, fillHeight);

                float alpha = 1.0;
                float3 color = baseCol.rgb;

                if (_ShowEllipse >= 0.5) {
                    if (insideEllipse) color *= _EllipseMul;
                    else if (belowEllipse) color *= _TintDarken;
                    else alpha = 0.0;
                } else {
                    if (insideEllipse || !belowEllipse) alpha = 0.0;
                    else if (belowEllipse) color *= _TintDarken;
                }

                // ===============================
                // 💡 基于世界空间法线的光照
                // ===============================
                float3 worldNormal = i.worldNormal;
                float3 viewDir = normalize(i.viewDir);

                // 光照方向（世界空间，固定来自上方）
                float3 lightDir = normalize(float3(0.3, 1.0, 0.2));

                // 环境 + 漫反射
                float NdotL = saturate(dot(worldNormal, lightDir));
                float3 diffuse = color * (0.6 + 0.4 * NdotL);

                // 高光 - 使用世界空间法线
                float3 halfDir = normalize(lightDir + viewDir);
                float spec = pow(saturate(dot(worldNormal, halfDir)), 32 * _Gloss);
                float3 specular = _SpecularColor.rgb * spec;

                // Fresnel 边缘光
                float fresnel = pow(1.0 - saturate(dot(worldNormal, viewDir)), _FresnelPower);

                // 组合光照
                color = lerp(color * _InnerDarken, diffuse + specular + fresnel * 0.2, insideEllipse);

                // 应用透明
                alpha *= dissolveMask;

                return float4(color, baseCol.a * alpha);
            }
            ENDHLSL
        }
    }
}