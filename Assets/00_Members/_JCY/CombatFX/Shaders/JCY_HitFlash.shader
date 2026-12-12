// 적 피격 연출용 스프라이트 셰이더.
// 맞는 순간 스프라이트 전체를 _Tint 색으로 덮고, 공격 방향(_Direction)으로 밝은 띠가 훑고 지나가며 원래 색으로 돌아온다.
// _Direction 이 (0,0) 이면 가운데에서 원형으로 퍼진다. (평타는 원형)
// _Phase 0 -> 1 이 피격 연출 진행도, _Strength 가 세기. 값은 JCY_HitFlashFx 가 MaterialPropertyBlock 으로 넣어준다.
Shader "JCY/CombatFX/HitFlash"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Tint ("Hit Tint", Color) = (1, 1, 1, 1)
        _Direction ("Direction (xy, 0 = 원형)", Vector) = (0, 0, 0, 0)
        _Phase ("Phase", Range(0, 1)) = 0
        _Strength ("Strength", Range(0, 1)) = 1
        // xy = 스프라이트 로컬 좌하단, zw = 로컬 크기 (스크립트가 sprite.bounds 로 채움)
        [HideInInspector] _SpriteRect ("Sprite Rect", Vector) = (-0.5, -0.5, 1, 1)
        // xy = 스프라이트 한 프레임의 픽셀 수 (띠를 픽셀 단위로 끊어 그리기 위함)
        [HideInInspector] _SpritePixels ("Sprite Pixels", Vector) = (64, 64, 0, 0)
        // xy = 월드 기준 밀림 오프셋 (트랜스폼은 건드리지 않고 그릴 때만 민다)
        [HideInInspector] _PushWS ("Push Offset", Vector) = (0, 0, 0, 0)

        [HideInInspector] _Color ("Tint", Color) = (1, 1, 1, 1)
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1, 1, 1, 1)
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
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _Tint;
                float4 _Direction;
                float _Phase;
                float _Strength;
                float4 _SpriteRect;
                float4 _SpritePixels;
                float4 _PushWS;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 frameUV : TEXCOORD1; // 스프라이트 한 프레임 안에서의 0~1 좌표 (아래가 0)
                half4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes input)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                SetUpSpriteInstanceProperties();

                // 뒤집기 전 좌표로 프레임 좌표를 잡는다. 좌우 반전은 스크립트가 방향 값을 뒤집어 맞춘다.
                o.frameUV = (input.positionOS.xy - _SpriteRect.xy) / max(_SpriteRect.zw, 1e-4);

                float3 positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                float3 positionWS = TransformObjectToWorld(positionOS);
                positionWS.xy += _PushWS.xy;
                o.positionCS = TransformWorldToHClip(positionWS);
                o.uv = input.uv;
                o.color = input.color * _Color * unity_SpriteColor;
                return o;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 baseColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;

                // 픽셀 단위로 끊어서 계산해야 도트 느낌이 유지된다.
                float2 pixels = max(_SpritePixels.xy, 1.0);
                float2 uv = (floor(input.frameUV * pixels) + 0.5) / pixels;

                float2 dir = _Direction.xy;
                float axis = dot(uv - 0.5, dir) + 0.5;
                if (length(dir) < 0.1)
                    axis = distance(uv, float2(0.49, 0.47)) * 1.65;

                float band = 1.0 - smoothstep(0.026, 0.14, abs(axis - _Phase * 1.04));
                float envelope = (1.0 - _Phase) * _Strength;
                half3 light = lerp(_Tint.rgb, half3(1, 1, 1), band * 0.33);
                half3 rgb = lerp(baseColor.rgb, light, min(0.94, envelope * (0.73 + band * 0.68)));
                return half4(rgb, baseColor.a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
