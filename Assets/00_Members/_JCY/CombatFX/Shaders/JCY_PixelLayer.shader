// 도트 연출 한 장을 화면에 그리는 셰이더.
// CPU 가 그린 색 버퍼(_ColorTex) 와 빛 버퍼(_LightTex) 를 받아, 사이트(PixelFX composite) 와 같은 방식으로 합친다.
//  - 불투명한 칸: 색 + 빛
//  - 반투명/빈 칸: 빛이 알파를 끌어올려 빛만 있는 곳도 보이게 한다
// 텍스처는 위쪽 줄이 0번 줄로 올라오므로 v 를 뒤집어 읽는다. 왼쪽을 보는 캐릭터면 _FlipX 로 좌우를 뒤집는다.
Shader "JCY/CombatFX/PixelLayer"
{
    Properties
    {
        [NoScaleOffset] _ColorTex ("Color", 2D) = "black" {}
        [NoScaleOffset] _LightTex ("Light", 2D) = "black" {}
        _Alpha ("Alpha", Range(0, 1)) = 1
        _FlipX ("Flip X", Float) = 0
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "PreviewType" = "Plane" }

        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_ColorTex);
            TEXTURE2D(_LightTex);
            SAMPLER(sampler_point_clamp);

            CBUFFER_START(UnityPerMaterial)
                float _Alpha;
                float _FlipX;
            CBUFFER_END

            struct Attributes { float3 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS);
                float2 uv = v.uv;
                if (_FlipX > 0.5) uv.x = 1.0 - uv.x;
                uv.y = 1.0 - uv.y;
                o.uv = uv;
                return o;
            }

            // 버퍼 값은 화면(감마) 기준이라, 리니어 프로젝트면 마지막에 바꿔 준다.
            half3 JcyToLinear(half3 c)
            {
                half3 lo = c / 12.92;
                half3 hi = pow(max((c + 0.055) / 1.055, 1e-4), 2.4);
                return lerp(hi, lo, step(c, 0.04045));
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_ColorTex, sampler_point_clamp, i.uv);
                half3 l = SAMPLE_TEXTURE2D(_LightTex, sampler_point_clamp, i.uv).rgb;

                half3 rgb = c.rgb;
                half a = c.a;
                if (a >= 0.999)
                {
                    rgb = min(1.0, rgb + l);
                    a = 1.0;
                }
                else
                {
                    half3 pre = rgb * a + l;
                    half na = min(1.0, max(a, max(l.r, max(l.g, l.b))));
                    if (na > 0.0)
                    {
                        rgb = min(1.0, pre / na);
                        a = na;
                    }
                }

                #if !defined(UNITY_COLORSPACE_GAMMA)
                rgb = JcyToLinear(rgb);
                #endif
                return half4(rgb, a * _Alpha);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
