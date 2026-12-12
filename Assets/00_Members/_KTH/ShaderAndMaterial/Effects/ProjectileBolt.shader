// 원거리 딜러 평타 투사체(빛나는 화살/탄). 쿼드의 +X 쪽이 머리, -X 쪽이 꼬리.
// 파티클을 3D Start Size(가로로 긴 쿼드)로 쓰므로 _Aspect = SizeX / SizeY 로 맞춰야 머리가 둥글게 나온다.
Shader "KTH/Effects/ProjectileBolt"
{
    Properties
    {
        [HDR]_Color("Edge Color", Color) = (1, 0.78, 0.3, 1)
        [HDR]_CoreColor("Core Color", Color) = (1, 1, 0.9, 1)
        _Intensity("Intensity", Range(0, 10)) = 2.5
        _Aspect("Quad Aspect (SizeX / SizeY)", Range(1, 8)) = 3.5
        _Width("Head Width", Range(0.05, 0.9)) = 0.42
        _TailWidth("Tail Width", Range(0, 0.9)) = 0.02
        _Taper("Taper", Range(0.2, 4)) = 1.3
        _Softness("Edge Softness", Range(0.001, 0.5)) = 0.08
        _Glow("Glow", Range(0, 2)) = 0.55
        _GlowFalloff("Glow Falloff", Range(1, 30)) = 7
        _Flicker("Flicker", Range(0, 1)) = 0.15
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
                float _Aspect;
                float _Width;
                float _TailWidth;
                float _Taper;
                float _Softness;
                float _Glow;
                float _GlowFalloff;
                float _Flicker;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float2 p = i.uv * 2.0 - 1.0;
                float px = p.x * _Aspect;                    // 세로 단위로 보정한 가로 좌표
                float headX = _Aspect - _Width - _Softness;  // 둥근 머리 중심
                float tailX = -_Aspect;

                // 0 = 꼬리 끝, 1 = 머리
                float t = saturate((px - tailX) / max(headX - tailX, 1e-4));
                float w = lerp(_TailWidth, _Width, pow(t, _Taper));

                // 꼬리 → 머리로 두꺼워지는 캡슐 거리장
                float d = length(float2(max(px - headX, 0.0), p.y)) - w;
                float body = 1.0 - smoothstep(-_Softness, _Softness, d);

                float core = saturate(-d / max(w, 1e-3));    // 1 = 중심선
                float hot = pow(core, 1.5) * t;

                float edgeMask = (1.0 - smoothstep(0.7, 1.0, abs(p.y))) * (1.0 - smoothstep(0.9, 1.0, abs(p.x)));
                float glow = exp(-max(d, 0.0) * _GlowFalloff) * _Glow * t * edgeMask;

                float tailFade = smoothstep(0.0, 0.35, t);
                float flicker = 1.0 - _Flicker * (0.5 + 0.5 * sin(_Time.y * 60.0 + px * 8.0));

                float alpha = saturate((body * tailFade * flicker + glow) * i.color.a);
                half3 col = lerp(_Color.rgb, _CoreColor.rgb, saturate(hot * body)) * _Intensity * i.color.rgb;
                return half4(col * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
