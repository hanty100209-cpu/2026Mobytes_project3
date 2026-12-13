using UnityEngine;
using UnityEngine.UI;

// 만화 집중선 UI (파티클 없이 직접 그림)
// 가운데를 비우고 바깥에서 안쪽으로 뾰족해지는 선을 그리고, 짧은 간격으로 다시 뿌려서 촥촥 깜빡이게 함.
// 켜질 때마다 처음부터 재생 → 등장(팝) → 유지 → 사라짐. 편집 모드에서는 항상 보이게 해서 모양 확인 가능.
[ExecuteAlways]
[RequireComponent(typeof(CanvasRenderer))]
public class RewardFocusLines : MaskableGraphic
{
    [Header("선 모양")]
    [SerializeField] private int lineCount = 48;
    [Tooltip("가운데 비어 있는 원의 반지름")]
    [SerializeField] private float innerRadius = 170f;
    [Tooltip("선이 안쪽으로 들쭉날쭉 들어오는 정도")]
    [SerializeField] private float innerJitter = 70f;
    [Tooltip("선이 끝나는 바깥 반지름 (캐릭터 주변에만 보이게)")]
    [SerializeField] private float outerRadius = 420f;
    [Tooltip("바깥쪽 선 굵기 (최소~최대)")]
    [SerializeField] private Vector2 lineWidth = new Vector2(6f, 22f);
    [SerializeField] private Color lineColor = Color.white;
    [SerializeField] private Color accentColor = new Color(1f, 0.82f, 0.32f);
    [Range(0f, 1f)]
    [SerializeField] private float accentRatio = 0.35f;

    [Header("후광 (캐릭터 뒤 은은한 빛)")]
    [Tooltip("후광 반지름 (0이면 후광 없음)")]
    [SerializeField] private float glowRadius = 230f;
    [Tooltip("가운데 색. 알파가 진하기 (살짝만 = 0.3 정도)")]
    [SerializeField] private Color glowColor = new Color(1f, 0.86f, 0.5f, 0.3f);
    [Tooltip("숨쉬듯 커졌다 작아지는 정도")]
    [SerializeField] private float glowPulse = 0.05f;

    [Header("깜빡임")]
    [Tooltip("이 간격마다 선 배치를 새로 뿌림 (작을수록 빠르게 촥촥)")]
    [SerializeField] private float flickerInterval = 0.06f;
    [Tooltip("초당 회전 각도")]
    [SerializeField] private float rotateSpeed = 8f;

    [Header("재생")]
    [SerializeField] private float duration = 3f;
    [SerializeField] private float fadeIn = 0.08f;
    [SerializeField] private float fadeOut = 0.4f;
    [Tooltip("등장할 때 안쪽 원이 이만큼 크게 시작했다가 줄어듦 (팝)")]
    [SerializeField] private float popScale = 1.6f;

    private float _time;
    private float _flickerTimer;
    private int _seed;
    private float _alpha = 1f;
    private float _innerScale = 1f;

    protected override void OnEnable()
    {
        base.OnEnable();
        raycastTarget = false;
        Restart();
    }

    public void Restart()
    {
        _time = 0f;
        _flickerTimer = 0f;
        _seed = Random.Range(0, int.MaxValue);
        Evaluate();
        SetVerticesDirty();
    }

    private void Update()
    {
        var dt = Application.isPlaying ? Time.unscaledDeltaTime : 1f / 60f;
        _time += dt;

        _flickerTimer += dt;
        if (_flickerTimer >= flickerInterval)
        {
            _flickerTimer = 0f;
            _seed = Random.Range(0, int.MaxValue);
        }

        rectTransform.localRotation = Quaternion.Euler(0f, 0f, _time * rotateSpeed);
        Evaluate();
        SetVerticesDirty();
    }

    private void Evaluate()
    {
        // 편집 모드에서는 항상 보이게 (Update가 띄엄띄엄 불려서 사라진 채로 멈추는 것 방지)
        if (!Application.isPlaying)
        {
            _alpha = 1f;
            _innerScale = 1f;
            return;
        }

        if (_time < fadeIn) _alpha = Mathf.Clamp01(_time / Mathf.Max(fadeIn, 0.0001f));
        else if (_time > duration - fadeOut) _alpha = Mathf.Clamp01((duration - _time) / Mathf.Max(fadeOut, 0.0001f));
        else _alpha = 1f;

        // 처음 0.2초 동안 크게 → 원래 크기로 (안쪽 빈 원이 확 조여드는 느낌)
        var t = Mathf.Clamp01(_time / 0.2f);
        _innerScale = Mathf.Lerp(popScale, 1f, 1f - (1f - t) * (1f - t));
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (lineCount <= 0 || _alpha <= 0f) return;

        AddGlow(vh);

        var state = Random.state;
        Random.InitState(_seed);

        var step = 360f / lineCount;
        for (var i = 0; i < lineCount; i++)
        {
            // 일부 선은 건너뛰어 듬성듬성 깜빡이게
            if (Random.value < 0.15f) continue;

            var angle = (i * step + Random.Range(-step * 0.45f, step * 0.45f)) * Mathf.Deg2Rad;
            var dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            var side = new Vector2(-dir.y, dir.x);

            var inner = (innerRadius + Random.Range(0f, innerJitter)) * _innerScale;
            var halfWidth = Random.Range(lineWidth.x, lineWidth.y) * 0.5f;

            var baseColor = Random.value < accentRatio ? accentColor : lineColor;
            var tipColor = baseColor;
            tipColor.a = 0f; // 뾰족한 끝은 투명하게 사라짐
            var outColor = baseColor;
            outColor.a *= _alpha * color.a * Random.Range(0.55f, 1f);

            var tip = dir * inner;
            var outer = dir * outerRadius;

            var start = vh.currentVertCount;
            vh.AddVert(tip, tipColor, Vector4.zero);
            vh.AddVert(outer + side * halfWidth, outColor, Vector4.zero);
            vh.AddVert(outer - side * halfWidth, outColor, Vector4.zero);
            vh.AddTriangle(start, start + 1, start + 2);
        }

        Random.state = state;
    }

    // 가운데는 glowColor, 바깥으로 갈수록 투명해지는 원 (선보다 먼저 그려서 선 뒤에 깔림)
    private void AddGlow(VertexHelper vh)
    {
        if (glowRadius <= 0f || glowColor.a <= 0f) return;

        const int segments = 48;
        var radius = glowRadius * (1f + Mathf.Sin(_time * 4f) * glowPulse);

        var center = glowColor;
        center.a *= _alpha * color.a;
        var edge = center;
        edge.a = 0f;

        var start = vh.currentVertCount;
        vh.AddVert(Vector3.zero, center, Vector4.zero);
        for (var i = 0; i <= segments; i++)
        {
            var a = i * Mathf.PI * 2f / segments;
            vh.AddVert(new Vector3(Mathf.Cos(a), Mathf.Sin(a)) * radius, edge, Vector4.zero);
        }
        for (var i = 0; i < segments; i++)
            vh.AddTriangle(start, start + 1 + i, start + 2 + i);
    }
}
