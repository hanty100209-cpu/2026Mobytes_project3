Shader "Mobytes/Byproduct Absorb"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend One One, Zero One
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float3 positionOS : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float2 centered = input.uv * 2.0 - 1.0;
                float distance = input.uv.y < 0.0 ? abs(centered.x) : length(centered);
                half halo = 1.0 - smoothstep(0.0, 1.0, distance);
                half core = 1.0 - smoothstep(0.08, 0.38, distance);
                half3 light = input.color.rgb * halo * 0.32 + lerp(input.color.rgb, half3(1, 1, 1), 0.55) * core * 0.72;
                return half4(light * input.color.a, 0);
            }
            ENDHLSL
        }
    }
}
