// 한 장짜리 일러스트를 영역별로 살짝 비틀어 Live2D 처럼 숨쉬기/흔들림/둥실거림을 주는 UI 셰이더.
// 영역 값은 LiveTitle_JCY.cs 가 넣어준다.
Shader "JCY/UI/LiveTitle"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15

        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"
        CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #define MAX_WARP 12
            #define MAX_TWINKLE 12

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex        : SV_POSITION;
                fixed4 color         : COLOR;
                float2 texcoord      : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            float4 _MainTex_ST;

            // 스프라이트가 텍스처 안에서 차지하는 UV 영역 (x, y, w, h)
            float4 _SpriteUV;
            // x: 이미지 가로/세로 비율, y: 시간(스크립트에서 넣음)
            float4 _LiveInfo;
            float4 _SafeY;

            float  _WarpCount;
            float4 _WarpRect[MAX_WARP];   // xMin, yMin, xMax, yMax (0~1, 왼쪽 아래 기준)
            float4 _WarpParam[MAX_WARP];  // mode(0 숨쉬기, 1 상하, 2 흔들기, 3 좌우), 세기, 속도, 위상
            float4 _WarpAnchor[MAX_WARP]; // 기준점 x, y (영역 안 0~1), 가장자리 부드러움, 0

            float  _TwinkleCount;
            float4 _Twinkle[MAX_TWINKLE];      // 중심 x, y, 반지름, 세기
            float4 _TwinkleParam[MAX_TWINKLE]; // 속도, 위상, 0, 0

            float4 _ShineRect;  // 반짝 빛줄기가 지나갈 영역
            float4 _ShineParam; // 세기, 주기(초), 폭, 기울기

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);
                OUT.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                OUT.color = v.color * _Color;
                return OUT;
            }

            float BoxMask(float2 n, float4 r, float feather)
            {
                float f = max(feather, 1e-4);
                float2 a = smoothstep(0, f, n - r.xy);
                float2 b = smoothstep(0, f, r.zw - n);
                return a.x * a.y * b.x * b.y;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float t = _LiveInfo.y;
                float boost = max(_LiveInfo.z, 1.0);
                float aspect = max(_LiveInfo.x, 1e-4);

                // 스프라이트 기준 0~1 좌표
                float2 n = (IN.texcoord - _SpriteUV.xy) / _SpriteUV.zw;
                // 원화의 발끝과 왕관을 안전 영역 안에 두고 남는 공간은 잔디와 하늘로 채운다.
                float feet = lerp(_SafeY.x, _SafeY.y, 0.242);
                float crown = lerp(_SafeY.x, _SafeY.y, 0.955);
                float body = (n.y - feet) / max(crown - feet, 0.01);
                n.y = n.y < feet ? n.y * (0.23 / max(feet, 0.01))
                    : n.y > crown ? 1.0 - (1.0 - n.y) * 0.03 / max(1.0 - crown, 0.01)
                    : lerp(0.23, 0.97, body);
                n.x = (n.x - 0.5) * clamp(aspect / 0.5, 0.89, 1.0) + 0.5;
                float2 offset = 0;

                [loop]
                for (int i = 0; i < MAX_WARP; i++)
                {
                    if (i >= (int)_WarpCount) break;
                    float4 r = _WarpRect[i];
                    float4 p = _WarpParam[i];
                    float4 an = _WarpAnchor[i];
                    float w = BoxMask(n, r, an.z);
                    if (w <= 0) continue;

                    float2 anchor = lerp(r.xy, r.zw, an.xy);
                    float s = p.y * boost * sin(t * p.z + p.w);
                    float2 d = n - anchor;
                    float2 src = n;
                    int mode = (int)round(p.x);

                    if (mode == 0)
                    {
                        // 숨쉬기: 기준점에서 세로로 늘었다 줄었다, 가로는 반대로 살짝
                        src = anchor + d * float2(1.0 + s * 0.35, 1.0 / (1.0 + s));
                    }
                    else if (mode == 1)
                    {
                        src = n - float2(0, s);
                    }
                    else if (mode == 2)
                    {
                        // 기준점 중심 회전 (비율 보정)
                        float2 q = d * float2(aspect, 1);
                        float c = cos(-s), sn = sin(-s);
                        q = float2(q.x * c - q.y * sn, q.x * sn + q.y * c);
                        src = anchor + q / float2(aspect, 1);
                    }
                    else
                    {
                        src = n - float2(s, 0);
                    }

                    offset += (src - n) * w;
                }

                float2 sn2 = n + offset;
                float2 uv = _SpriteUV.xy + saturate(sn2) * _SpriteUV.zw;

                half4 color = (tex2D(_MainTex, uv) + _TextureSampleAdd) * IN.color;

                // 반짝임 (별, 크리스탈 등)
                float2 pix = float2(aspect, 1);
                [loop]
                for (int j = 0; j < MAX_TWINKLE; j++)
                {
                    if (j >= (int)_TwinkleCount) break;
                    float4 tw = _Twinkle[j];
                    float4 tp = _TwinkleParam[j];
                    float dist = length((n - tw.xy) * pix) / max(tw.z, 1e-4);
                    float fall = saturate(1 - dist);
                    fall *= fall;
                    float pulse = pow(saturate(sin(t * tp.x + tp.y) * 0.5 + 0.5), 3);
                    color.rgb += color.rgb * tw.w * pulse * fall;
                }

                // 타이틀 위를 지나가는 빛줄기
                if (_ShineParam.x > 0)
                {
                    float m = BoxMask(n, _ShineRect, 0.01);
                    float2 local = (n - _ShineRect.xy) / max(_ShineRect.zw - _ShineRect.xy, 1e-4);
                    float period = max(_ShineParam.y, 0.1);
                    float prog = frac(t / period) * 2.0 - 0.5; // 주기 앞쪽 절반에만 지나감
                    float x = local.x + local.y * _ShineParam.w;
                    float band = saturate(1 - abs(x - prog) / max(_ShineParam.z, 1e-3));
                    band = band * band;
                    color.rgb += color.rgb * band * m * _ShineParam.x;
                }

                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif

                color.rgb *= color.a;
                return color;
            }
        ENDCG
        }
    }
}
