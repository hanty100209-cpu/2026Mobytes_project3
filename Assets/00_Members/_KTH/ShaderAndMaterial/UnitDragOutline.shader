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
        [MaterialToggle] _ZWrite ("ZWrite", Float) = 0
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
        ZWrite [_ZWrite]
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
            CBUFFER_END

            Varyings Vertex(Attributes input)
            {
                UNITY_SKINNED_VERTEX_COMPUTE(input);
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                Varyings output = CommonUnlitVertex(input);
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
