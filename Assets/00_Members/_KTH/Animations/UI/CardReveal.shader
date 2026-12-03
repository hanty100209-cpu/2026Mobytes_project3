Shader "Mobytes/UI/CardReveal"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 tint : COLOR;
            };

            Varyings Vert(appdata_full input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.uv = input.texcoord.xy;
                output.tint = input.color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float progress = saturate(input.tint.a);
                float2 card = (input.uv - 0.5) / 0.86 + 0.5;
                float2 edge = min(card, 1.0 - card);
                float nearestEdge = min(edge.x, edge.y);
                float surface = smoothstep(-0.02, 0.025, nearestEdge);
                float falloff = smoothstep(0.0, 0.15, progress)
                    * (1.0 - smoothstep(0.30, 1.0, progress));

                float2 center = (card - 0.5) * float2(1.35, 1.0);
                float flash = (1.0 - smoothstep(0.03, 0.76, length(center))) * surface;
                float rim = 1.0 - smoothstep(0.003, 0.09, abs(nearestEdge));
                float sweepPosition = lerp(-0.45, 1.65, progress);
                float sweepDistance = abs(card.x + card.y * 0.34 - sweepPosition);
                float sweep = (1.0 - smoothstep(0.025, 0.21, sweepDistance)) * surface;

                half3 light = lerp(input.tint.rgb, half3(1.0, 1.0, 1.0), sweep * 0.5);
                half opacity = saturate((flash * 0.55 + rim * 0.48 + sweep * 0.77) * falloff);
                return half4(light * opacity, opacity);
            }
            ENDCG
        }
    }
}
