// 근접 공격 반달(초승달) 슬래시. 쿼드의 +X 방향으로 볼록한 호를 위→아래로 휘두른다.
// 진행도: 파티클 Custom Vertex Stream의 AgePercent(TEXCOORD0.z). _ManualProgress >= 0이면 그 값을 쓴다(머티리얼 미리보기용).
Shader "KTH/Effects/Slash"
{
    Properties
    {
        [HDR]_Color("Edge Color", Color) = (0.45, 0.85, 1, 1)
        [HDR]_CoreColor("Core Color", Color) = (1, 1, 1, 1)
        _Intensity("Intensity", Range(0, 10)) = 2
        _ArcAngle("Arc Angle (deg)", Range(30, 330)) = 170
        _Radius("Radius", Range(0.1, 1)) = 0.85
        _Thickness("Thickness", Range(0.01, 1)) = 0.32
        _Trail("Trail Length", Range(0.05, 1.5)) = 0.7
        _Softness("Outer Edge Softness", Range(0.001, 0.2)) = 0.03
        _StreakDensity("Streak Density", Range(0, 150)) = 60
        _StreakStrength("Streak Strength", Range(0, 1)) = 0.3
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
                float _ArcAngle;
                float _Radius;
                float _Thickness;
                float _Trail;
                float _Softness;
                float _StreakDensity;
                float _StreakStrength;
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

            half4 frag(Varyings i) : SV_Target
            {
                float t = saturate(_ManualProgress >= 0 ? _ManualProgress : i.uv.z);

                float2 p = i.uv.xy * 2.0 - 1.0;
                float r = length(p);
                float a = atan2(p.y, p.x);                 // 0 = +X
                float halfArc = radians(_ArcAngle) * 0.5;
                float f = (halfArc - a) / (2.0 * halfArc);  // 0 = 위(시작), 1 = 아래(끝)
                float inArc = step(0.0, f) * step(f, 1.0);

                // 머리가 빠르게 지나가고 꼬리가 따라오는 스윕
                float ease = 1.0 - pow(1.0 - t, 3.0);
                float head = ease * (1.0 + _Trail);
                float tail = head - _Trail;
                float inTrail = step(tail, f) * step(f, head);
                float k = saturate((f - tail) / _Trail);    // 1 = 머리

                // 초승달 두께: 머리쪽 두껍고 꼬리/호 양끝은 얇게
                float endTaper = sqrt(saturate(sin(saturate(f) * PI)));
                float headTaper = sqrt(saturate((head - f) / 0.12));      // 머리 끝을 둥글게
                float w = max(_Thickness * pow(k, 0.7) * endTaper * headTaper, 1e-4);

                float d = _Radius - r;                      // 바깥 가장자리 기준 안쪽 거리
                float mask = smoothstep(-_Softness, 0.0, d) * (1.0 - smoothstep(w * 0.35, w, d));

                float g = saturate(1.0 - d / w);            // 1 = 바깥 가장자리
                float streak = 1.0 - _StreakStrength * (0.5 + 0.5 * sin(r * _StreakDensity));

                float alpha = mask * inArc * inTrail * sqrt(k) * streak;
                alpha *= 1.0 - smoothstep(0.85, 1.0, t);
                alpha = saturate(alpha * i.color.a);

                half3 col = lerp(_Color.rgb, _CoreColor.rgb, pow(g, 4.0)) * _Intensity * i.color.rgb;
                return half4(col * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
