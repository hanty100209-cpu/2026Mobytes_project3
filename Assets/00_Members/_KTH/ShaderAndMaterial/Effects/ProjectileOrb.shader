// 평타 투사체(구체/크리스탈/별). 밝은 코어 + 부드러운 광 + 회전하는 꽃잎 링 + 맥동.
// _Shape: 0 = 원(구체), 1 = 다이아몬드(크리스탈), 2 = 4각 별(반짝임). _ShapeSpin으로 모양 자체를 회전.
Shader "KTH/Effects/ProjectileOrb"
{
    Properties
    {
        _Shape("Shape (0 Circle, 1 Diamond, 2 Star)", Range(0, 2)) = 0
        _ShapeSpin("Shape Spin Speed", Range(-20, 20)) = 0
        [HDR]_Color("Edge Color", Color) = (0.72, 0.45, 1, 1)
        [HDR]_CoreColor("Core Color", Color) = (1, 0.95, 1, 1)
        _Intensity("Intensity", Range(0, 10)) = 2.5
        _CoreRadius("Core Radius", Range(0.05, 0.8)) = 0.28
        _GlowPower("Glow Power", Range(0.5, 8)) = 2.2
        _RingRadius("Ring Radius", Range(0.1, 0.95)) = 0.62
        _RingWidth("Ring Width", Range(0.01, 0.4)) = 0.07
        _RingStrength("Ring Strength", Range(0, 2)) = 0.7
        _Petals("Petals", Range(1, 12)) = 5
        _SpinSpeed("Spin Speed", Range(-30, 30)) = 6
        _PulseSpeed("Pulse Speed", Range(0, 40)) = 14
        _PulseAmount("Pulse Amount", Range(0, 0.4)) = 0.12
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
                float _CoreRadius;
                float _GlowPower;
                float _RingRadius;
                float _RingWidth;
                float _RingStrength;
                float _Petals;
                float _SpinSpeed;
                float _PulseSpeed;
                float _PulseAmount;
                float _Shape;
                float _ShapeSpin;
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
                float rawR = length(p);
                float pulse = 1.0 + _PulseAmount * sin(_Time.y * _PulseSpeed);

                float ang = _Time.y * _ShapeSpin;
                float cs = cos(ang);
                float sn = sin(ang);
                float2 q = float2(p.x * cs - p.y * sn, p.x * sn + p.y * cs);

                float circleR = length(q);
                float diamondR = (abs(q.x) + abs(q.y)) * 0.85;
                float starR = pow(sqrt(abs(q.x)) + sqrt(abs(q.y)), 2.0) * 1.1;
                float shapeR = _Shape < 0.5 ? circleR : (_Shape < 1.5 ? diamondR : starR);

                float r = shapeR / pulse;
                float a = atan2(q.y, q.x);

                float core = 1.0 - smoothstep(_CoreRadius * 0.5, _CoreRadius, r);
                float glow = pow(saturate(1.0 - r), _GlowPower);

                float petals = 0.5 + 0.5 * sin(a * _Petals + _Time.y * _SpinSpeed);
                float ring = (1.0 - smoothstep(0.0, _RingWidth, abs(r - _RingRadius))) * lerp(0.25, 1.0, petals) * _RingStrength;

                float edge = 1.0 - smoothstep(0.85, 1.0, rawR); // 쿼드 경계에서 잘리지 않도록
                float alpha = saturate((core + glow * 0.8 + ring) * edge * i.color.a);

                half3 col = lerp(_Color.rgb, _CoreColor.rgb, saturate(core + glow * glow)) * _Intensity * i.color.rgb;
                return half4(col * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
