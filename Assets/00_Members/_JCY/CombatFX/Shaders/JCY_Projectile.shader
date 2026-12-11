// 평타 발사체 (화살·결정·구슬·물약) 를 도트로 그리는 셰이더.
// 쿼드 한가운데가 발사체 머리 끝이고, _Dir 방향으로 날아간다. 쿼드는 회전시키지 않는다 (도트 격자 유지).
// 값은 JCY_ProjectileFx 가 MaterialPropertyBlock 으로 넣어준다.
Shader "JCY/CombatFX/Projectile"
{
    Properties
    {
        _Ramp2 ("Ramp 2 (잔상)", Color) = (0.17, 0.36, 0.21, 1)
        _Ramp3 ("Ramp 3", Color) = (0.26, 0.54, 0.27, 1)
        _Ramp4 ("Ramp 4", Color) = (0.47, 0.73, 0.35, 1)
        _Ramp6 ("Ramp 6 (가장 밝은 색)", Color) = (0.96, 1, 0.87, 1)
        _Accent ("Accent (물약 줄무늬)", Color) = (0.8, 0.62, 0.9, 1)
        _Dir ("Direction (xy)", Vector) = (1, 0, 0, 0)
        // 0 구슬, 1 화살(삼연사형), 2 화살(이연사형), 3 결정, 4 물약
        _Shape ("Shape", Float) = 1
        _HeadLen ("Head Length (px)", Float) = 14
        _TrailLen ("Trail Length (px)", Float) = 18
        _TrailAlpha ("Trail Alpha", Range(0, 1)) = 0.47
        _SizePx ("Quad Size (px)", Float) = 80
        _Alpha ("Alpha", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" "PreviewType" = "Plane" }

        Blend One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "JCY_CombatFxCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Ramp2;
                half4 _Ramp3;
                half4 _Ramp4;
                half4 _Ramp6;
                half4 _Accent;
                float4 _Dir;
                float _Shape;
                float _HeadLen;
                float _TrailLen;
                float _TrailAlpha;
                float _SizePx;
                float _Alpha;
            CBUFFER_END

            struct Attributes { float3 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS);
                o.uv = v.uv;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                // 픽셀 칸 좌표. (0,0) 칸이 머리 끝.
                float2 p = floor((i.uv - 0.5) * _SizePx + 0.5);

                float2 dir = normalize(_Dir.xy + float2(1e-5, 0));
                float2 side = float2(-dir.y, dir.x);
                // q.x = 진행 방향 거리, q.y = 옆 방향 거리
                float2 q = float2(dot(p, dir), dot(p, side));

                float L = _HeadLen;
                int shape = (int)round(_Shape);
                FxAccum acc = FxEmpty();

                // 잔상 꼬리
                FxOver(acc, _Ramp2.rgb, _TrailAlpha * FxSegment(q, float2(-_TrailLen, 0), float2(0, 0)));

                if (shape == 0) // 구슬
                {
                    FxOver(acc, _Ramp4.rgb, FxDisc(q, float2(0, 0), 3.0));
                    FxOver(acc, _Ramp6.rgb, FxDisc(q, float2(1, 0), 1.6));
                    FxOver(acc, _Ramp3.rgb, 0.78 * FxSegment(q, float2(-L, 0), float2(-1, 0)));
                }
                else if (shape == 1) // 화살 (삼연사형)
                {
                    FxOver(acc, _Ramp4.rgb, FxSegment(q, float2(-L, 0), float2(0, 0)));
                    FxOver(acc, _Ramp6.rgb, FxTriangle(q, float2(1, 0), float2(-4, 2), float2(-4, -2)));
                    FxOver(acc, _Ramp3.rgb, FxQuad(q, float2(-L, 0), float2(-L + 3, -3), float2(-L + 7, 0), float2(-L + 3, 3)));
                }
                else if (shape == 2) // 화살 (이연사형)
                {
                    FxOver(acc, _Ramp4.rgb, FxSegment(q, float2(-L, 0), float2(0, 0)));
                    FxOver(acc, _Ramp6.rgb, FxQuad(q, float2(2, 0), float2(-4, 2), float2(-5, 0), float2(-4, -2)));
                    FxOver(acc, _Ramp3.rgb, FxQuad(q, float2(-L - 2, 0), float2(-L + 2, -2), float2(-L + 5, 0), float2(-L + 2, 2)));
                }
                else if (shape == 3) // 결정
                {
                    FxOver(acc, _Ramp4.rgb, FxQuad(q, float2(3, 0), float2(-2, 4), float2(-L, 0), float2(-3, -4)));
                    FxOver(acc, _Ramp6.rgb, FxQuad(q, float2(2, 0), float2(-2, 1), float2(-L * 0.8, 0), float2(-2, -4)));
                }
                else // 물약 (회전하지 않고 화면 기준으로 그린다)
                {
                    FxAdd(acc, _Ramp4.rgb, 0.3 * FxGlow(p, float2(0, 0), 8.0));
                    float body = max(max(
                        FxTriangle(p, float2(-4, 2), float2(-2, 5), float2(2, 4)),
                        FxTriangle(p, float2(-4, 2), float2(2, 4), float2(4, -1))),
                        max(FxTriangle(p, float2(-4, 2), float2(4, -1), float2(2, -4)),
                            FxTriangle(p, float2(-4, 2), float2(2, -4), float2(-3, -4))));
                    FxOver(acc, _Ramp3.rgb, body);
                    FxOver(acc, _Accent.rgb, FxSegment(p, float2(-2, -1), float2(1, -1)));
                    FxOver(acc, _Ramp6.rgb, FxSegment(p, float2(-3, 5), float2(-1, 6)));
                }

                return half4(acc.rgb, acc.a) * _Alpha;
            }
            ENDHLSL
        }
    }
    Fallback Off
}
