// 적 피격 위치에서 터지는 플래시: 중심 섬광 + 퍼지는 링 + 십자 스파크.
// 진행도: 파티클 AgePercent(TEXCOORD0.z). _ManualProgress >= 0이면 그 값을 사용.
Shader "KTH/Effects/HitBurst"
{
    Properties
    {
        [HDR]_Color("Edge Color", Color) = (1, 0.75, 0.35, 1)
        [HDR]_CoreColor("Core Color", Color) = (1, 1, 1, 1)
        _Intensity("Intensity", Range(0, 10)) = 2
        _CoreSize("Core Size", Range(0.01, 1)) = 0.35
        _RingRadius("Ring Max Radius", Range(0.1, 1)) = 0.9
        _RingWidth("Ring Width", Range(0.01, 0.5)) = 0.12
        _RingAlpha("Ring Alpha", Range(0, 1)) = 0.8
        _StarLength("Star Length", Range(0, 1)) = 0.95
        _StarSharpness("Star Sharpness", Range(5, 120)) = 45
        _ManualProgress("Manual Progress (-1 = Particle Age)", Range(-1, 1)) = -1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" "PreviewType"="Plane" }
        Blend One OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "Unlit"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _CoreColor;
                float _Intensity;
                float _CoreSize;
                float _RingRadius;
                float _RingWidth;
                float _RingAlpha;
                float _StarLength;
                float _StarSharpness;
                float _ManualProgress;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float4 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float3 uv : TEXCOORD0;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.color = v.color;
                o.uv = v.uv.xyz;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float t = saturate(_ManualProgress >= 0 ? _ManualProgress : i.uv.z);
                float2 p = i.uv.xy * 2.0 - 1.0;
                float r = length(p);

                float ease = 1.0 - pow(1.0 - t, 3.0);
                float fade = 1.0 - t;

                float coreR = _CoreSize * (1.0 - t * 0.8) + 1e-4;
                float core = (1.0 - smoothstep(0.0, coreR, r)) * fade * fade;

                float ringR = ease * _RingRadius;
                float ringW = _RingWidth * fade + 1e-4;
                float ring = (1.0 - smoothstep(0.0, ringW, abs(r - ringR))) * fade;

                float len = _StarLength * (1.0 - ease) + 1e-4;
                float lineH = exp(-abs(p.y) * _StarSharpness) * (1.0 - smoothstep(0.0, len, abs(p.x)));
                float lineV = exp(-abs(p.x) * _StarSharpness) * (1.0 - smoothstep(0.0, len * 0.7, abs(p.y)));
                float star = (lineH + lineV) * fade;

                float hot = saturate(core + star);
                float alpha = saturate((core + ring * _RingAlpha + star) * i.color.a);

                half3 col = lerp(_Color.rgb, _CoreColor.rgb, hot) * _Intensity * i.color.rgb;
                return half4(col * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
