using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 한 장짜리 타이틀 일러스트를 영역별로 살짝 비틀어서 Live2D 처럼 움직이게 한다.
/// 타이틀 Image 오브젝트에 붙이고 Live Shader 칸에 JCY/UI/LiveTitle 셰이더를 넣으면 된다.
/// 영역 좌표는 이미지 기준 0~1 (왼쪽 아래가 0,0). 오브젝트를 선택하면 Scene 창에 영역이 보인다.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(Image))]
public class LiveTitle_JCY : MonoBehaviour, IMaterialModifier
{
    public enum WarpMode
    {
        Breathe = 0, // 기준점에서 세로로 늘었다 줄었다 (숨쉬기)
        Bob = 1,     // 위아래로 둥실
        Sway = 2,    // 기준점 중심으로 살짝 회전 (지팡이, 머리카락 등)
        Slide = 3,   // 좌우로 살랑
    }

    [Serializable]
    public class WarpRegion
    {
        public string name = "Region";
        public bool enabled = true;
        public WarpMode mode = WarpMode.Breathe;
        [Tooltip("이미지 기준 0~1 영역 (x, y = 왼쪽 아래, width, height)")]
        public Rect rect = new Rect(0.3f, 0.3f, 0.3f, 0.3f);
        [Tooltip("영역 안에서의 기준점 (0~1). 숨쉬기는 발밑(0.5, 0)이 자연스럽다")]
        public Vector2 anchor = new Vector2(0.5f, 0f);
        [Tooltip("숨쉬기: 늘어나는 비율 / 상하·좌우: 이동 거리 / 흔들기: 라디안")]
        public float amplitude = 0.01f;
        public float speed = 2f;
        public float phase = 0f;
        [Tooltip("가장자리를 부드럽게 섞는 폭 (영역 크기의 절반보다 작게)")]
        public float feather = 0.03f;
    }

    [Serializable]
    public class TwinklePoint
    {
        public string name = "Star";
        public bool enabled = true;
        public Vector2 position = new Vector2(0.5f, 0.5f);
        [Tooltip("이미지 세로 길이 기준 반지름")]
        public float radius = 0.03f;
        public float intensity = 0.8f;
        public float speed = 3f;
        public float phase = 0f;
    }

    const int MaxWarp = 12;
    const int MaxTwinkle = 12;

    [SerializeField] Shader liveShader;
    [SerializeField] bool useUnscaledTime = true;
    [Tooltip("재생하지 않아도 에디터에서 움직임을 미리 보기")]
    [SerializeField] bool previewInEditor = true;
    [Tooltip("움직임이 잘 보이는지 확인할 때 잠깐 키워서 보는 배율 (평소엔 1)")]
    [SerializeField, Range(1f, 10f)] float testBoost = 1f;

    [Header("타이틀 빛줄기")]
    [SerializeField] bool shineEnabled = true;
    [SerializeField] Rect shineRect = new Rect(0.15f, 0.72f, 0.68f, 0.25f);
    [SerializeField, Range(0f, 2f)] float shineIntensity = 0.6f;
    [SerializeField] float shinePeriod = 4f;
    [SerializeField, Range(0.02f, 0.5f)] float shineWidth = 0.12f;
    [SerializeField] float shineTilt = 0.35f;

    [Header("움직일 영역")]
    [SerializeField] List<WarpRegion> regions = new List<WarpRegion>();

    [Header("반짝이는 점")]
    [SerializeField] List<TwinklePoint> twinkles = new List<TwinklePoint>();

    Image image;
    Material material;

    readonly Vector4[] warpRect = new Vector4[MaxWarp];
    readonly Vector4[] warpParam = new Vector4[MaxWarp];
    readonly Vector4[] warpAnchor = new Vector4[MaxWarp];
    readonly Vector4[] twinkle = new Vector4[MaxTwinkle];
    readonly Vector4[] twinkleParam = new Vector4[MaxTwinkle];

    static readonly int SpriteUVId = Shader.PropertyToID("_SpriteUV");
    static readonly int LiveInfoId = Shader.PropertyToID("_LiveInfo");
    static readonly int SafeYId = Shader.PropertyToID("_SafeY");
    static readonly int WarpCountId = Shader.PropertyToID("_WarpCount");
    static readonly int WarpRectId = Shader.PropertyToID("_WarpRect");
    static readonly int WarpParamId = Shader.PropertyToID("_WarpParam");
    static readonly int WarpAnchorId = Shader.PropertyToID("_WarpAnchor");
    static readonly int TwinkleCountId = Shader.PropertyToID("_TwinkleCount");
    static readonly int TwinkleId = Shader.PropertyToID("_Twinkle");
    static readonly int TwinkleParamId = Shader.PropertyToID("_TwinkleParam");
    static readonly int ShineRectId = Shader.PropertyToID("_ShineRect");
    static readonly int ShineParamId = Shader.PropertyToID("_ShineParam");

    void Reset()
    {
#if UNITY_EDITOR
        liveShader = Shader.Find("JCY/UI/LiveTitle");
#endif
        ApplyEverwallPreset();
    }

    void OnEnable()
    {
        image = GetComponent<Image>();
        if (liveShader == null) liveShader = Shader.Find("JCY/UI/LiveTitle");
        if (liveShader == null)
        {
            Debug.LogWarning("[LiveTitle_JCY] JCY/UI/LiveTitle 셰이더를 찾지 못했습니다. Live Shader 칸에 넣어주세요.", this);
            return;
        }

        material = new Material(liveShader) { name = "LiveTitle (Instance)", hideFlags = HideFlags.HideAndDontSave };
        image.SetMaterialDirty();
        PushStatic();
        PushTime();

#if UNITY_EDITOR
        EditorApplication.update -= EditorTick;
        EditorApplication.update += EditorTick;
#endif
    }

    void OnDisable()
    {
#if UNITY_EDITOR
        EditorApplication.update -= EditorTick;
#endif
        if (image != null) image.SetMaterialDirty();
        if (material != null)
        {
            if (Application.isPlaying) Destroy(material);
            else DestroyImmediate(material);
            material = null;
        }
    }

    // Image 의 Material 칸은 건드리지 않고, 그릴 때만 우리 머티리얼로 바꿔 끼운다
    public Material GetModifiedMaterial(Material baseMaterial)
    {
        if (!isActiveAndEnabled || material == null) return baseMaterial;
        if (baseMaterial != null && baseMaterial.HasProperty("_Stencil"))
        {
            // Mask 아래에 있을 때 스텐실 값이 유지되도록 복사
            material.CopyPropertiesFromMaterial(baseMaterial);
            PushStatic();
            PushTime();
        }
        return material;
    }

    void OnValidate()
    {
        if (material != null) PushStatic();
    }

    void Update()
    {
        if (material == null) return;
        PushTime();
    }

#if UNITY_EDITOR
    double lastRepaint;

    void EditorTick()
    {
        if (Application.isPlaying || material == null || !previewInEditor) return;
        if (EditorApplication.timeSinceStartup - lastRepaint < 1.0 / 30.0) return;
        lastRepaint = EditorApplication.timeSinceStartup;
        PushTime();
        // Game, Simulator 창까지 다시 그리기 (에디터에서는 변화가 없으면 화면을 안 그림)
        UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        EditorApplication.QueuePlayerLoopUpdate();
    }
#endif

    float CurrentTime()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying) return (float)EditorApplication.timeSinceStartup;
#endif
        return useUnscaledTime ? Time.unscaledTime : Time.time;
    }

    void PushTime()
    {
        var rt = (RectTransform)transform;
        float aspect = rt.rect.height > 0.01f ? rt.rect.width / rt.rect.height : 1f;
        material.SetVector(LiveInfoId, new Vector4(aspect, CurrentTime(), testBoost, 0));
        var safe = Screen.safeArea;
        float height = Mathf.Max(1, Screen.height);
        material.SetVector(SafeYId, safe.height > 0
            ? new Vector4(safe.yMin / height, safe.yMax / height, 0, 0)
            : new Vector4(0, 1, 0, 0));

        // 스프라이트가 아틀라스에 들어가 있어도 맞도록 매번 UV 영역을 갱신
        Vector4 uv = new Vector4(0, 0, 1, 1);
        if (image != null && image.sprite != null)
        {
            Vector4 outer = UnityEngine.Sprites.DataUtility.GetOuterUV(image.sprite);
            uv = new Vector4(outer.x, outer.y, outer.z - outer.x, outer.w - outer.y);
        }
        material.SetVector(SpriteUVId, uv);
    }

    void PushStatic()
    {
        int wc = 0;
        for (int i = 0; i < regions.Count && wc < MaxWarp; i++)
        {
            var r = regions[i];
            if (r == null || !r.enabled) continue;
            warpRect[wc] = new Vector4(r.rect.xMin, r.rect.yMin, r.rect.xMax, r.rect.yMax);
            warpParam[wc] = new Vector4((int)r.mode, r.amplitude, r.speed, r.phase);
            warpAnchor[wc] = new Vector4(r.anchor.x, r.anchor.y, r.feather, 0);
            wc++;
        }
        for (int i = wc; i < MaxWarp; i++) { warpRect[i] = warpParam[i] = warpAnchor[i] = Vector4.zero; }

        int tc = 0;
        for (int i = 0; i < twinkles.Count && tc < MaxTwinkle; i++)
        {
            var t = twinkles[i];
            if (t == null || !t.enabled) continue;
            twinkle[tc] = new Vector4(t.position.x, t.position.y, t.radius, t.intensity);
            twinkleParam[tc] = new Vector4(t.speed, t.phase, 0, 0);
            tc++;
        }
        for (int i = tc; i < MaxTwinkle; i++) { twinkle[i] = twinkleParam[i] = Vector4.zero; }

        material.SetFloat(WarpCountId, wc);
        material.SetVectorArray(WarpRectId, warpRect);
        material.SetVectorArray(WarpParamId, warpParam);
        material.SetVectorArray(WarpAnchorId, warpAnchor);
        material.SetFloat(TwinkleCountId, tc);
        material.SetVectorArray(TwinkleId, twinkle);
        material.SetVectorArray(TwinkleParamId, twinkleParam);
        material.SetVector(ShineRectId, new Vector4(shineRect.xMin, shineRect.yMin, shineRect.xMax, shineRect.yMax));
        material.SetVector(ShineParamId, new Vector4(shineEnabled ? shineIntensity : 0f, shinePeriod, shineWidth, shineTilt));
    }

    /// <summary>에버월 타이틀 그림에 맞춘 기본 영역. 컴포넌트 메뉴(⋮)의 "Everwall 기본값 적용"으로도 다시 넣을 수 있다.</summary>
    [ContextMenu("Everwall 기본값 적용")]
    public void ApplyEverwallPreset()
    {
        regions = new List<WarpRegion>
        {
            // 로고: 둥실 + 살짝 커졌다 작아졌다
            new WarpRegion { name = "로고 둥실", mode = WarpMode.Bob, rect = new Rect(0.12f, 0.70f, 0.74f, 0.29f), amplitude = 0.007f, speed = 1.6f, phase = 0f, feather = 0.05f },
            new WarpRegion { name = "로고 숨쉬기", mode = WarpMode.Breathe, rect = new Rect(0.14f, 0.71f, 0.70f, 0.26f), anchor = new Vector2(0.5f, 0.5f), amplitude = 0.020f, speed = 1.6f, phase = 1.2f, feather = 0.05f },

            // 뒷줄
            new WarpRegion { name = "은발 기사", rect = new Rect(0.09f, 0.46f, 0.32f, 0.21f), amplitude = 0.020f, speed = 2.0f, phase = 0.0f },
            new WarpRegion { name = "보라 마법사", rect = new Rect(0.37f, 0.48f, 0.30f, 0.24f), amplitude = 0.018f, speed = 1.8f, phase = 2.1f },
            new WarpRegion { name = "마법사 지팡이", mode = WarpMode.Sway, rect = new Rect(0.59f, 0.58f, 0.17f, 0.16f), anchor = new Vector2(0.42f, 0.05f), amplitude = 0.05f, speed = 1.8f, phase = 2.6f, feather = 0.025f },
            new WarpRegion { name = "엘프 궁수", rect = new Rect(0.63f, 0.46f, 0.30f, 0.21f), amplitude = 0.020f, speed = 2.2f, phase = 4.0f },

            // 앞줄
            new WarpRegion { name = "금발 방패", rect = new Rect(0.01f, 0.24f, 0.38f, 0.25f), amplitude = 0.018f, speed = 2.1f, phase = 1.0f },
            new WarpRegion { name = "붉은 악마", rect = new Rect(0.30f, 0.22f, 0.42f, 0.26f), amplitude = 0.021f, speed = 2.4f, phase = 3.1f },
            new WarpRegion { name = "보라 검사", rect = new Rect(0.68f, 0.22f, 0.31f, 0.25f), amplitude = 0.018f, speed = 1.9f, phase = 5.0f },
        };

        twinkles = new List<TwinklePoint>
        {
            new TwinklePoint { name = "별 왼쪽 위", position = new Vector2(0.048f, 0.934f), radius = 0.025f, intensity = 1.0f, speed = 2.5f, phase = 0f },
            new TwinklePoint { name = "별 왼쪽", position = new Vector2(0.106f, 0.880f), radius = 0.02f, intensity = 1.0f, speed = 3.1f, phase = 1.5f },
            new TwinklePoint { name = "별 위", position = new Vector2(0.680f, 0.973f), radius = 0.02f, intensity = 1.0f, speed = 2.7f, phase = 3.0f },
            new TwinklePoint { name = "크리스탈", position = new Vector2(0.075f, 0.660f), radius = 0.06f, intensity = 0.5f, speed = 1.7f, phase = 0.7f },
            new TwinklePoint { name = "지팡이 끝", position = new Vector2(0.680f, 0.695f), radius = 0.035f, intensity = 0.7f, speed = 2.2f, phase = 2.0f },
            new TwinklePoint { name = "번개", position = new Vector2(0.970f, 0.430f), radius = 0.03f, intensity = 0.8f, speed = 3.5f, phase = 4.2f },
        };

        shineEnabled = true;
        shineRect = new Rect(0.15f, 0.72f, 0.68f, 0.25f);

        if (material != null) PushStatic();
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        var rt = transform as RectTransform;
        if (rt == null) return;
        Rect r = rt.rect;

        Vector3 ToWorld(Vector2 n) => rt.TransformPoint(new Vector3(r.xMin + n.x * r.width, r.yMin + n.y * r.height, 0));

        foreach (var w in regions)
        {
            if (w == null || !w.enabled) continue;
            Gizmos.color = w.mode == WarpMode.Sway ? Color.magenta : w.mode == WarpMode.Bob ? Color.cyan : Color.green;
            Vector3 a = ToWorld(new Vector2(w.rect.xMin, w.rect.yMin));
            Vector3 b = ToWorld(new Vector2(w.rect.xMax, w.rect.yMin));
            Vector3 c = ToWorld(new Vector2(w.rect.xMax, w.rect.yMax));
            Vector3 d = ToWorld(new Vector2(w.rect.xMin, w.rect.yMax));
            Gizmos.DrawLine(a, b); Gizmos.DrawLine(b, c); Gizmos.DrawLine(c, d); Gizmos.DrawLine(d, a);
            Vector2 an = new Vector2(Mathf.Lerp(w.rect.xMin, w.rect.xMax, w.anchor.x), Mathf.Lerp(w.rect.yMin, w.rect.yMax, w.anchor.y));
            Gizmos.DrawWireSphere(ToWorld(an), HandleUtility.GetHandleSize(ToWorld(an)) * 0.05f);
            Handles.Label(d, w.name);
        }

        Gizmos.color = Color.yellow;
        foreach (var t in twinkles)
        {
            if (t == null || !t.enabled) continue;
            Vector3 p = ToWorld(t.position);
            float worldR = (rt.TransformPoint(new Vector3(0, t.radius * r.height, 0)) - rt.TransformPoint(Vector3.zero)).magnitude;
            Gizmos.DrawWireSphere(p, worldR);
        }
    }
#endif
}
