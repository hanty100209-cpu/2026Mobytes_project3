using System.Collections;
using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using _KTH._02_Scripts.CoreLib.Pool;
using UnityEngine;

namespace _KTH._02_Scripts.CoreLib.Effect
{
    public class EffectPlayer : MonoBehaviour, IPoolable
    {
        private const int PixelFrameCount = 8;
        private static readonly Dictionary<Texture2D, Sprite[]> PixelFrames = new();

        [SerializeField] private Texture2D pixelStrip;
        [SerializeField] private bool pixelDirectional;
        [SerializeField] private float pixelDuration = 0.36f;

        private WaitForSeconds _delaySec;
        private float _duration;

        private ParticleSystem _particle;
        private SpriteRenderer _pixelRenderer;
        private Sprite[] _frames;

        private void Awake()
        {
            _particle = GetComponent<ParticleSystem>();
            if (pixelStrip != null)
            {
                if (!PixelFrames.TryGetValue(pixelStrip, out _frames))
                {
                    int width = pixelStrip.width / PixelFrameCount;
                    _frames = new Sprite[PixelFrameCount];
                    for (int i = 0; i < _frames.Length; i++)
                        _frames[i] = Sprite.Create(pixelStrip, new Rect(width * i, 0, width, pixelStrip.height),
                            new Vector2(0.5f, 0.5f), 48f, 0, SpriteMeshType.FullRect);
                    PixelFrames.Add(pixelStrip, _frames);
                }

                var particleRenderer = GetComponent<ParticleSystemRenderer>();
                var visual = new GameObject("Pixel Effect");
                visual.transform.SetParent(transform, false);
                visual.layer = gameObject.layer;
                _pixelRenderer = visual.AddComponent<SpriteRenderer>();
                _pixelRenderer.sortingLayerID = particleRenderer.sortingLayerID;
                _pixelRenderer.sortingOrder = particleRenderer.sortingOrder;
                _pixelRenderer.enabled = false;
                return;
            }

            _duration = _particle.main.duration;
            _delaySec = new WaitForSeconds(_duration);
        }

        [field: SerializeField] public PoolItemSO Item { get; private set; }
        public GameObject GameObject => gameObject;

        public void ResetItem()
        {
            if (_pixelRenderer != null)
            {
                _pixelRenderer.enabled = false;
                return;
            }
            _particle.Stop();
            _particle.Simulate(0);
        }

        public void SetPositionAndPlay(Vector3 position, float visualScale = 1f)
        {
            transform.position = position;
            if (_pixelRenderer != null)
            {
                if (!pixelDirectional) transform.rotation = Quaternion.identity;
                _pixelRenderer.transform.localScale = Vector3.one * visualScale;
                StartCoroutine(PlayPixelEffect());
                return;
            }
            _particle.Play();
            StartCoroutine(DelayAndGotoPool());
        }

        private IEnumerator PlayPixelEffect()
        {
            _pixelRenderer.enabled = true;
            float elapsed = 0f;
            while (elapsed < pixelDuration)
            {
                int frame = Mathf.Min((int)(elapsed / pixelDuration * _frames.Length), _frames.Length - 1);
                _pixelRenderer.sprite = _frames[frame];
                yield return null;
                elapsed += Time.deltaTime;
            }
            _pixelRenderer.enabled = false;
            PoolManager.Instance.Push(this);
        }

        private IEnumerator DelayAndGotoPool()
        {
            yield return _delaySec;
            PoolManager.Instance.Push(this);
        }
    }
}
