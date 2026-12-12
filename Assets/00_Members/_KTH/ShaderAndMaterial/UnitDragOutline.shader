Shader "Mobytes/Unit Drag Outline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
        [HideInInspector] _AuraDepthPush ("Aura Depth Push", Float) = 100
        _OutlineAlpha ("Outline Alpha", Range(0, 1)) = 0
        _OutlineColor ("Outline Color", Color) = (1,1,1,1)
        [PerRendererData] _AuraOutline ("Aura Outline", Color) = (0,0,0,0)
        [PerRendererData] _AbsorbOutline ("Absorption Flash", Color) = (0,0,0,0)
        [PerRendererData] _PoisonBladeTexture ("Poison Blade Mask", 2D) = "black" {}
        [PerRendererData] _PoisonBladeActive ("Poison Blade Active", Float) = 0
        _OutlineWidth ("Width (sprite pixels)", Range(1, 3)) = 1
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "CanUseSpriteAtlas"="True" }
        Cull Off
        // 유닛 모양대로 깊이를 기록해, 더 뒤쪽 깊이에 그려지는 강화 오라(Effekseer)가 유닛에 가려지게 한다.
        // 스프라이트끼리는 정렬 순서대로 그려져야 하므로 깊이 비교는 하지 않는다.
        ZWrite On
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma multi_compile_instancing
            #pragma multi_compile _ DEBUG_DISPLAY SKINNED_SPRITE

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
                UNITY_SKINNED_VERTEX_INPUTS
            };

            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 color : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"

            TEXTURE2D(_PoisonBladeTexture);
            SAMPLER(sampler_PoisonBladeTexture);

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float4 _MainTex_TexelSize;
                float _OutlineAlpha;
                half4 _OutlineColor;
                half4 _AuraOutline;
                half4 _AbsorbOutline;
                float _PoisonBladeActive;
                float _OutlineWidth;
                float _AuraDepthPush;
            CBUFFER_END

            Varyings Vertex(Attributes input)
            {
                UNITY_SKINNED_VERTEX_COMPUTE(input);
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                Varyings output = CommonUnlitVertex(input);
                // 깊이만 카메라에서 멀리 밀어서 기록한다. 화면 위치는 그대로라 보이는 모습은 같고,
                // 유닛 근처(같은 Z)에서 재생되는 공격·피격 이펙트는 이 깊이에 가려지지 않는다.
                float3 positionWS = TransformObjectToWorld(input.positionOS);
                output.positionCS.z = TransformWorldToHClip(positionWS + float3(0, 0, _AuraDepthPush)).z;
                output.color = input.color * _Color * unity_SpriteColor;
                return output;
            }

            half AlphaAt(float2 uv)
            {
                return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).a;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half4 color = CommonUnlitFragment(input, input.color);
                // 투명한 부분은 깊이를 남기지 않도록 버린다.
                clip(color.a - 0.05);
                if (_PoisonBladeActive > 0 && color.a > 0)
                {
                    half4 poison = SAMPLE_TEXTURE2D(_PoisonBladeTexture, sampler_PoisonBladeTexture, input.uv);
                    color.rgb = lerp(color.rgb, poison.rgb, poison.a);
                }
                if ((_OutlineAlpha <= 0 && _AuraOutline.a <= 0 && _AbsorbOutline.a <= 0) || color.a <= 0) return color;

                float2 uv = input.uv;
                float2 offset = _MainTex_TexelSize.xy * _OutlineWidth;
                half nearbyAlpha = min(
                    min(AlphaAt(uv + float2(offset.x, 0)), AlphaAt(uv - float2(offset.x, 0))),
                    min(AlphaAt(uv + float2(0, offset.y)), AlphaAt(uv - float2(0, offset.y))));
                half edge = saturate(AlphaAt(uv) - nearbyAlpha);
                color.rgb = lerp(color.rgb, _AuraOutline.rgb, edge * _AuraOutline.a);
                color.rgb = lerp(color.rgb, _AbsorbOutline.rgb, _AbsorbOutline.a * (0.13 + edge * 0.87));
                color.rgb = lerp(color.rgb, _OutlineColor.rgb, edge * _OutlineAlpha * _OutlineColor.a);
                return color;
            }
            ENDHLSL
        }
    }
    FallBack "Sprites/Default"
}
