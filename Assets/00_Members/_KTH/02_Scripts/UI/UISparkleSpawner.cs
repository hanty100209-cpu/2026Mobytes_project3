using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH._02_Scripts.UI
{
    /// <summary>
    /// Screen Space - Overlay Canvas 위에서 동작하는 경량 UI 스파클 파티클 스포너.
    /// GUI PRO Kit 파티클 텍스처를 사용해 로비/타이틀/가챠 화면에 반짝이는 연출을 추가합니다.
    /// </summary>
    public class UISparkleSpawner : MonoBehaviour
    {
        [Header("Particle Sprites")]
        [SerializeField] private Sprite[] sparkleSprites;

        [Header("Spawn Settings")]
        [SerializeField] private int maxParticles = 18;
        [SerializeField] private float minSize = 18f;
        [SerializeField] private float maxSize = 46f;
        [SerializeField] private float minDuration = 1.6f;
        [SerializeField] private float maxDuration = 3.2f;
        [SerializeField] private bool fireflyMotion;
        [SerializeField] private float riseSpeed = 35f;
        [SerializeField] private float maxAlpha = 0.85f;
        [SerializeField] private Color tintA = new Color(1f, 0.95f, 0.65f, 1f);
        [SerializeField] private Color tintB = new Color(0.75f, 0.92f, 1f, 1f);

        private struct ParticleItem
        {
            public RectTransform Rect;
            public Image Image;
            public float Elapsed;
            public float Duration;
            public float BaseSize;
            public float RotSpeed;
            public float DriftX;
            public float Phase;
            public Color BaseColor;
        }

        private RectTransform _container;
        private readonly List<ParticleItem> _pool = new List<ParticleItem>();

        private void Awake()
        {
            _container = GetComponent<RectTransform>();
            if (sparkleSprites == null || sparkleSprites.Length == 0) return;

            for (int i = 0; i < maxParticles; i++)
            {
                var go = new GameObject($"UISparkle_{i}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                go.transform.SetParent(_container, false);
                var rect = go.GetComponent<RectTransform>();
                var img = go.GetComponent<Image>();
                img.raycastTarget = false;
                img.preserveAspect = true;

                var item = new ParticleItem
                {
                    Rect = rect,
                    Image = img
                };
                ResetParticle(ref item, randomProgress: true);
                _pool.Add(item);
            }
        }

        private void Update()
        {
            if (_pool.Count == 0) return;
            float dt = Time.unscaledDeltaTime;

            for (int i = 0; i < _pool.Count; i++)
            {
                var p = _pool[i];
                p.Elapsed += dt;
                if (p.Elapsed >= p.Duration)
                {
                    ResetParticle(ref p, randomProgress: false);
                }

                float t = Mathf.Clamp01(p.Elapsed / p.Duration);
                float pulse = Mathf.Sin(t * Mathf.PI);

                Vector2 pos = p.Rect.anchoredPosition;
                pos.y += riseSpeed * dt;
                pos.x += p.DriftX * dt;
                if (fireflyMotion)
                {
                    float sway = p.Phase + p.Elapsed * 2f;
                    pos.x += Mathf.Sin(sway) * 22f * dt;
                    pos.y += Mathf.Cos(sway * 1.4f) * 15f * dt;
                    pulse *= .35f + .65f * Mathf.Pow(.5f + .5f * Mathf.Sin(sway * 1.9f), 2f);
                }
                p.Rect.anchoredPosition = pos;

                p.Rect.localEulerAngles += new Vector3(0f, 0f, p.RotSpeed * dt);
                float scale = 0.45f + 0.55f * pulse;
                p.Rect.localScale = new Vector3(scale, scale, 1f);

                Color c = p.BaseColor;
                c.a = pulse * maxAlpha;
                p.Image.color = c;

                _pool[i] = p;
            }
        }

        private void ResetParticle(ref ParticleItem p, bool randomProgress)
        {
            Rect r = _container.rect;
            float halfW = Mathf.Max(200f, r.width * 0.5f);
            float halfH = Mathf.Max(300f, r.height * 0.5f);

            p.Image.sprite = sparkleSprites[Random.Range(0, sparkleSprites.Length)];
            p.BaseSize = Random.Range(minSize, maxSize);
            p.Rect.sizeDelta = new Vector2(p.BaseSize, p.BaseSize);
            p.Rect.anchoredPosition = new Vector2(Random.Range(-halfW, halfW), Random.Range(-halfH, halfH));
            p.Duration = Random.Range(minDuration, maxDuration);
            p.Elapsed = randomProgress ? Random.Range(0f, p.Duration) : 0f;
            p.RotSpeed = Random.Range(-65f, 65f);
            p.DriftX = Random.Range(-12f, 12f);
            if (fireflyMotion) p.Phase = Random.Range(0f, 6.283185f);
            p.BaseColor = Color.Lerp(tintA, tintB, Random.value);
        }
    }
}
