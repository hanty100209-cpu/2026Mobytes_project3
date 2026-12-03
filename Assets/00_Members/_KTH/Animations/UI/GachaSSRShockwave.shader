Shader "Mobytes/UI/GachaSSRShockwave"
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
        Blend One One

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
                float2 centeredUv = input.uv - 0.5;
                float radialDistance = length(centeredUv * float2(0.635, 1.0));
                float waveRadius = lerp(0.045, 0.278, 1.0 - pow(1.0 - progress, 3.0));
                float waveDistance = abs(radialDistance - waveRadius);
                float core = 1.0 - smoothstep(0.0015, 0.0055, waveDistance);
                float glow = exp(-waveDistance * 73.0);
                float strength = saturate(progress * 14.0) * pow(1.0 - progress, 1.65);

                centeredUv *= 1.8;
                float2 card = abs(centeredUv) / float2(0.43, 0.43);
                float face = 1.0 - smoothstep(0.91, 1.0, max(card.x, card.y));
                float flash = exp(-progress * 5.5) * (1.0 - progress) * face;
                float sweepPosition = lerp(-0.65, 0.65, progress);
                float sweep = exp(-abs(centeredUv.x + centeredUv.y * 0.38 - sweepPosition) * 40.0);
                sweep *= face * sin(progress * 3.14159265);

                half3 shockwave = (core * half3(1.0, 0.84, 0.45) * 1.35
                    + glow * half3(1.0, 0.44, 0.10) * 0.65) * strength;
                half3 light = shockwave
                    + (flash * 0.82 + sweep * 0.25) * half3(1.0, 0.91, 0.64);
                return half4(light, 0.0);
            }
            ENDCG
        }
    }
}
