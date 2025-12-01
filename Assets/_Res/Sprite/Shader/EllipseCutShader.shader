Shader "Custom/EllipseCutShader_AntiAlias_NoBlackLine"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _Color ("Base Color", Color) = (1,1,1,1)

        _EllipseCenter ("Ellipse Center (UV)", Vector) = (0.5, 0.5, 0, 0)
        _EllipseRadius ("Ellipse Radius (UV)", Vector) = (0.3, 0.2, 0, 0)
        _Rotation ("Ellipse Rotation (Degrees)", Range(-180,180)) = 0
        _EllipseMul ("Ellipse Color Multiplier", Range(0,5)) = 2
        _TintDarken ("Tint Darken Multiplier", Range(0,1)) = 0.5
        [Toggle]_ShowEllipse ("Show Ellipse", Float) = 1

        _Fill ("Dissolve Fill Amount", Range(0,1)) = 1

        // 立体感相关参数
        _Gloss ("Glossiness", Range(0,1)) = 0.6
        _SpecularColor ("Specular Color", Color) = (1,1,1,1)
        _FresnelPower ("Fresnel Power", Range(0,10)) = 3
        _InnerDarken ("Inner Darken", Range(0,1)) = 0.3

        // 抗锯齿 + 黑线修复参数
        _AAStrength ("Anti-Alias Strength", Range(1, 4)) = 2.0
        _EdgeBrightness ("Edge Brightness补偿", Range(0.8, 1.5)) = 1.1 // 新增：边缘亮度补偿
        _ColorBlendSmooth ("Color Blend Smooth", Range(0.01, 0.1)) = 0.05 // 新增：颜色混合平滑度
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        LOD 100

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "Lighting.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _MainTex_TexelSize;
            float4 _Color;
            float2 _EllipseCenter;
            float2 _EllipseRadius;
            float _Rotation;
            float _EllipseMul;
            float _TintDarken;
            float _ShowEllipse;
            float _Fill;

            float _Gloss;
            float4 _SpecularColor;
            float _FresnelPower;
            float _InnerDarken;
            float _AAStrength;
            float _EdgeBrightness;
            float _ColorBlendSmooth;

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float3 viewDir : TEXCOORD2;
            };

            v2f vert(appdata v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.viewDir = normalize(_WorldSpaceCameraPos - o.worldPos);
                return o;
            }

            float2 Rotate(float2 p, float rotDeg) {
                float rad = radians(rotDeg);
                float s = sin(rad);
                float c = cos(rad);
                return float2(p.x * c - p.y * s, p.x * s + p.y * c);
            }

            fixed4 frag(v2f i) : SV_Target {
                float4 baseCol = tex2D(_MainTex, i.uv) * _Color;
                float3 color = baseCol.rgb;
                float alpha = baseCol.a;

                // ===============================
                // 1. 基础椭圆计算 + 抗锯齿宽度
                // ===============================
                float2 local = i.uv - _EllipseCenter;
                local = Rotate(local, -_Rotation);

                float ellipseRadiusX = max(_EllipseRadius.x, 1e-4);
                float ellipseRadiusY = max(_EllipseRadius.y, 1e-4);
                float nx = local.x / ellipseRadiusX;
                float ny = local.y / ellipseRadiusY;
                float ellipseDist = nx*nx + ny*ny;

                // 抗锯齿宽度（适配纹理和屏幕）
                float smoothWidth = length(_MainTex_TexelSize.xy) * _AAStrength;
                // 椭圆边缘平滑mask（0~1，1=内部，0=外部）
                float insideEllipse = smoothstep(1.0 + smoothWidth, 1.0 - smoothWidth, ellipseDist);
                // 椭圆下边缘平滑mask（0~1，1=下方，0=上方）
                float edgeY = sqrt(saturate(1 - nx*nx)) * ellipseRadiusY;
                float belowEllipse = smoothstep(-edgeY - smoothWidth, -edgeY + smoothWidth, local.y);
                belowEllipse = 1.0 - saturate(belowEllipse);

                // ===============================
                // 2. 消融效果（平滑边缘）
                // ===============================
                float fillHeight = lerp(-ellipseRadiusY, ellipseRadiusY, _Fill);
                float dissolveMask = smoothstep(fillHeight - smoothWidth, fillHeight + smoothWidth, local.y);
                dissolveMask = saturate(1.0 - dissolveMask);

                // ===============================
                // 3. 颜色混合
                // ===============================
                float3 ellipseColor = color * _EllipseMul;    // 椭圆内亮色
                float3 darkColor = color * _TintDarken;       // 椭圆下方暗色
                float3 mixedColor = color;

                if (_ShowEllipse >= 0.5) {
                    // insideEllipse从1→0时，颜色从亮色平滑过渡到暗色，无硬切
                    mixedColor = lerp(darkColor, ellipseColor, insideEllipse);
                    
                    // 颜色混合区扩大，避免过渡过窄导致黑线
                    float blendFactor = smoothstep(0.0, _ColorBlendSmooth, max(insideEllipse, belowEllipse));
                    color = mixedColor * blendFactor;

                    // alpha与颜色同步
                    alpha *= blendFactor * dissolveMask;
                } else {
                    // 隐藏椭圆模式不变
                    mixedColor = darkColor;
                    float blendFactor = (1.0 - insideEllipse) * belowEllipse;
                    color = mixedColor * blendFactor;
                    alpha *= blendFactor * dissolveMask;
                }

                // ===============================
                // 光照过渡（边缘补光，抵消黑线）
                // ===============================
                float validArea = max(insideEllipse, belowEllipse) * dissolveMask;
                if (validArea > 0.0) {
                    // 优化伪法线：边缘区域z分量更平缓，避免光照突变
                    float normalZ = smoothstep(0.0, 1.2, 1.0 - ellipseDist); // 扩大法线过渡范围
                    float3 normal = normalize(float3(nx * 0.8, ny * 0.8, normalZ)); // 减弱x/y分量，避免边缘光照过暗

                    float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
                    float3 viewDir = normalize(i.viewDir);

                    // 漫反射：边缘区域额外补光
                    float NdotL = saturate(dot(normal, lightDir));
                    // 椭圆边缘（insideEllipse 0.1~0.9）提升漫反射亮度
                    float edgeLightBoost = smoothstep(0.1, 0.3, insideEllipse) + smoothstep(0.7, 0.9, 1.0 - insideEllipse);
                    edgeLightBoost = saturate(edgeLightBoost * 0.5 + 1.0); // 补光强度1.0~1.5
                    float3 diffuse = color * (0.9 + NdotL * 0.7) * edgeLightBoost * _EdgeBrightness;

                    // 高光：边缘区域适当增强，避免暗线
                    float3 halfDir = normalize(lightDir + viewDir);
                    float NdotH = saturate(dot(normal, halfDir));
                    float specPower = pow(2.0, _Gloss * 10.0 + 2.0);
                    float spec = pow(NdotH, specPower) * (0.5 + insideEllipse * 0.5); // 椭圆边缘高光稍强
                    float3 specular = _SpecularColor.rgb * spec * 0.9;

                    // Fresnel边缘光：增强边缘亮度，抵消黑线
                    float fresnel = pow(1.0 - saturate(dot(normal, viewDir)), _FresnelPower);
                    float3 fresnelColor = fresnel * 0.5 * _SpecularColor.rgb; // 提升边缘光强度

                    // 内部暗化：减弱边缘区域的暗化效果
                    float innerDarkenFactor = smoothstep(0.2, 0.5, insideEllipse); // 边缘区域（insideEllipse<0.5）少暗化
                    color = lerp(diffuse + specular + fresnelColor, color * _InnerDarken, innerDarkenFactor * 0.6);
                }

                // ===============================
                // 5. 最终alpha平滑
                // ===============================
                alpha = saturate(alpha);
                // 边缘alpha额外平滑，避免透明过渡导致的暗线
                alpha *= smoothstep(0.0, smoothWidth * 3.0, validArea);

                return float4(color, alpha);
            }
            ENDHLSL
        }
    }
    FallBack "Transparent/VertexLit"
}