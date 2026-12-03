Shader "Mobytes/Effects/Nuclear Impact"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Progress ("Progress", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        Blend One One

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Progress;

            struct VertexInput
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct FragmentInput
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            FragmentInput vert(VertexInput input)
            {
                FragmentInput output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.uv = input.uv;
                return output;
            }

            float Hash(float x)
            {
                return frac(sin(x * 127.1) * 43758.5453);
            }

            float4 frag(FragmentInput input) : SV_Target
            {
                float t = saturate(_Progress);
                float2 p = input.uv * 2.0 - 1.0;
                float distanceFromCenter = length(p);
                float2 direction = normalize(p + float2(0.0001, 0.0));
                float angle = atan2(direction.y, direction.x);
                float fade = 1.0 - smoothstep(0.55, 1.0, t);
                float edge = 1.0 - smoothstep(0.82, 0.99, distanceFromCenter);

                float flash = exp(-distanceFromCenter * distanceFromCenter * 7.0) *
                              pow(1.0 - t, 9.0);

                float fireRadius = lerp(0.05, 0.56, 1.0 - pow(1.0 - t, 2.5));
                float lobes = sin(angle * 7.0 + t * 9.0) * 0.038 +
                              sin(angle * 13.0 - t * 6.0) * 0.019;
                float fireball = 1.0 - smoothstep(fireRadius * 0.15, max(fireRadius * 0.2, fireRadius + lobes), distanceFromCenter);
                fireball *= smoothstep(0.0, 0.08, t) * pow(1.0 - t, 1.5);

                float radius = lerp(0.05, 0.96, 1.0 - pow(1.0 - t, 1.7));
                float width = lerp(0.05, 0.013, t);
                float wave = 1.0 - smoothstep(width * 0.3, width, abs(distanceFromCenter - radius));
                wave *= fade * smoothstep(0.0, 0.035, t);
                float halo = 1.0 - smoothstep(0.0, 0.115, abs(distanceFromCenter - radius));

                float sector = (angle + UNITY_PI) * (28.0 / (2.0 * UNITY_PI));
                float seed = Hash(floor(sector));
                float sparkRadius = lerp(0.12, lerp(0.52, 0.96, seed), t);
                float spark = (1.0 - smoothstep(0.04, 0.13, abs(frac(sector) - 0.5))) *
                              (1.0 - smoothstep(0.012, 0.07, abs(distanceFromCenter - sparkRadius))) *
                              fade * smoothstep(0.03, 0.13, t);

                float3 color = float3(1.0, 0.94, 0.69) * flash * 1.35;
                color += float3(1.0, 0.37, 0.045) * fireball * 1.6;
                color += float3(1.0, 0.78, 0.36) * wave;
                color += float3(1.0, 0.26, 0.025) * halo * fade * 0.42;
                color += float3(1.0, 0.54, 0.12) * spark * 1.3;
                return float4(color * edge, 0.0);
            }
            ENDCG
        }
    }
}
