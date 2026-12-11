// 발사 순간 무기 끝에서 터지는 총구 섬광.
// 부드러운 빛 + 십자 모양 도트 반짝임이 _Age (0 -> 1) 동안 작아지며 사라진다.
// 값은 JCY_MuzzleFlashFx 가 MaterialPropertyBlock 으로 넣어준다.
Shader "JCY/CombatFX/MuzzleFlash"
{
    Properties
    {
        _Ramp4 ("Ramp 4 (빛)", Color) = (0.47, 0.73, 0.35, 1)
        _Ramp5 ("Ramp 5 (반짝임)", Color) = (0.68, 0.9, 0.5, 1)
        _Ramp6 ("Ramp 6 (반짝임 끝)", Color) = (0.96, 1, 0.87, 1)
        _Core ("Core", Color) = (1, 0.97, 0.87, 1)
        _Age ("Age", Range(0, 1)) = 0
        _FlashSize ("Flash Size (px)", Float) = 4
        _SizePx ("Quad Size (px)", Float) = 32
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
                half4 _Ramp4;
                half4 _Ramp5;
                half4 _Ramp6;
                half4 _Core;
                float _Age;
                float _FlashSize;
                float _SizePx;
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
                float2 cell = floor((i.uv - 0.5) * _SizePx + 0.5);
                float q = saturate(_Age);
                float alpha = (1.0 - q) * 0.8;
                float size = _FlashSize;

                FxAccum acc = FxEmpty();

                // 바깥쪽 넓은 빛
                FxAdd(acc, _Ramp4.rgb, alpha * 0.43 * FxGlow(cell, float2(0, 0), size * 2.0));

                // 십자 반짝임 (팔 길이가 점점 줄어든다)
                float n = round(size * (1.0 - q));
                if (n >= 1.0)
                {
                    float2 a = abs(cell);
                    float onCross = ((a.x < 0.5 && a.y >= 1.0 && a.y <= n) || (a.y < 0.5 && a.x >= 1.0 && a.x <= n)) ? 1.0 : 0.0;
                    float reach = max(a.x, a.y);
                    FxOver(acc, reach > n * 0.6 ? _Ramp6.rgb : _Ramp5.rgb, onCross);

                    if (n >= 3.0) FxOver(acc, _Ramp5.rgb, (a.x == 1.0 && a.y == 1.0) ? 1.0 : 0.0);
                    if (n >= 6.0) FxOver(acc, _Ramp6.rgb, (a.x == 2.0 && a.y == 2.0) ? 1.0 : 0.0);

                    FxOver(acc, _Core.rgb, (a.x < 0.5 && a.y < 0.5) ? 1.0 : 0.0);
                    FxAdd(acc, _Ramp5.rgb, alpha * FxGlow(cell, float2(0, 0), 4.0 + n * 2.0));
                }

                return half4(acc.rgb, acc.a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
