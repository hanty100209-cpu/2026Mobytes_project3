// 방패 밀치기: 방패 위치(쿼드 왼쪽)의 충격 섬광 + +X 방향으로 밀려나는 3겹 충격파 + 속도선.
// 진행도: 파티클 AgePercent(TEXCOORD0.z). _ManualProgress >= 0이면 그 값을 사용(미리보기용).
Shader "KTH/Effects/ShieldBash"
{
    Properties
    {
        [HDR]_Color("Wave Color", Color) = (1, 0.82, 0.4, 1)
        [HDR]_CoreColor("Core Color", Color) = (1, 1, 1, 1)
        _Intensity("Intensity", Range(0, 10)) = 2
        _OriginX("Origin X (-1~1)", Range(-1, 0)) = -0.75
        _MaxRadius("Push Distance", Range(0.3, 2)) = 1.45
        _HalfAngle("Spread Half Angle (deg)", Range(10, 90)) = 48
        _Thickness("Wave Thickness", Range(0.02, 0.6)) = 0.22
        _Softness("Front Edge Softness", Range(0.001, 0.2)) = 0.04
        _WaveCount2("2nd Wave Strength", Range(0, 1)) = 0.55
        _WaveCount3("3rd Wave Strength", Range(0, 1)) = 0.3
        _LineDensity("Speed Line Density", Range(0, 80)) = 26
        _LineStrength("Speed Line Strength", Range(0, 1)) = 0.6
        _FlashSize("Impact Flash Size", Range(1, 15)) = 5
        _FlashStrength("Impact Flash Strength", Range(0, 3)) = 1.5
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
                float _OriginX;
                float _MaxRadius;
                float _HalfAngle;
                float _Thickness;
                float _Softness;
                float _WaveCount2;
                float _WaveCount3;
                float _LineDensity;
                float _LineStrength;
                float _FlashSize;
                float _FlashStrength;
                float _ManualProgress;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float4 uv : TEXCOORD0; // xy = UV, z = AgePercent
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

            float Wave(float r, float t, float delay, float amp)
            {
                if (t < delay) return 0;
                float ti = saturate((t - delay) / (1.0 - delay));
                float e = 1.0 - pow(1.0 - ti, 3.0);
                float R = 0.15 + e * _MaxRadius;
                float w = _Thickness * (1.0 - 0.6 * ti) + 1e-4;
                float d = R - r;
                float band = smoothstep(-_Softness, 0.0, d) * (1.0 - smoothstep(0.0, w, d));
                return band * amp * (1.0 - ti);
            }

            half4 frag(Varyings i) : SV_Target
            {
                float t = saturate(_ManualProgress >= 0 ? _ManualProgress : i.uv.z);
                float2 p = i.uv.xy * 2.0 - 1.0;
                float2 q = float2(p.x - _OriginX, p.y);
                float r = length(q);
                float ang = abs(atan2(q.y, q.x));
                float h = radians(_HalfAngle);
                float angF = 1.0 - smoothstep(h * 0.45, h, ang);

                // 충격파 3겹
                float waves = Wave(r, t, 0.0, 1.0);
                waves = max(waves, Wave(r, t, 0.12, _WaveCount2));
                waves = max(waves, Wave(r, t, 0.24, _WaveCount3));

                // 속도선: 가로줄을 일부만 남기고 길이를 흩뿌림
                float e = 1.0 - pow(1.0 - t, 3.0);
                float R = 0.15 + e * _MaxRadius;
                float cell = floor(q.y * _LineDensity / PI + 0.5);
                float hsh = abs(frac(sin(cell * 12.9898) * 43758.5453));
                float keep = step(0.45, hsh);
                float off = hsh * 0.35;
                float lines = pow(abs(cos(q.y * _LineDensity)), 30.0) * keep
                            * smoothstep(R - 0.75 + off, R - 0.3 + off, r)
                            * (1.0 - smoothstep(R - 0.2, R, r)) * (1.0 - t);
                waves = max(waves, lines * _LineStrength);

                // 방패 위치 충격 섬광
                float flash = exp(-r * _FlashSize) * (1.0 - t) * (1.0 - t) * _FlashStrength;

                float alpha = saturate((waves * angF + flash) * i.color.a);
                float hot = saturate(flash + waves * waves);
                half3 col = lerp(_Color.rgb, _CoreColor.rgb, hot) * _Intensity * i.color.rgb;
                return half4(col * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
