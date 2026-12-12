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
        [SerializeField] private Texture2D pixelImpactStrip;
        [SerializeField] private bool pixelDirectional;
        [SerializeField] private float pixelDuration = 0.36f;
        [SerializeField] private float pixelDelay;
        [SerializeField] private float pixelForwardOffset;
        [SerializeField] private ParticleSystem skillShaderParticles;

        private WaitForSeconds _delaySec;
        private float _duration;

        private ParticleSystem _particle;
        private SpriteRenderer _pixelRenderer;
        private Vector3 _shaderOffset;
        private Vector3 _shaderScale;

        private void Awake()
        {
            _particle = GetComponent<ParticleSystem>();
            if (skillShaderParticles != null)
            {
                _shaderOffset = skillShaderParticles.transform.localPosition;
                _shaderScale = skillShaderParticles.transform.localScale;
            }
            if (pixelStrip != null)
            {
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
            StopAllCoroutines();
            if (_pixelRenderer != null)
            {
                _pixelRenderer.enabled = false;
                if (skillShaderParticles != null)
                    skillShaderParticles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                return;
            }
            _particle.Stop();
            _particle.Simulate(0);
        }

        public void SetPositionAndPlay(Vector3 position, float visualScale = 1f, bool impactOnly = false, Vector3? shaderOrigin = null)
        {
            transform.position = position;
            if (_pixelRenderer != null)
            {
                if (!pixelDirectional || impactOnly) transform.rotation = Quaternion.identity;
                if (!impactOnly) transform.position += transform.right * pixelForwardOffset;
                _pixelRenderer.transform.localScale = Vector3.one * visualScale;
                if (skillShaderParticles != null && !impactOnly)
                {
                    skillShaderParticles.transform.position = (shaderOrigin ?? position) + transform.TransformVector(_shaderOffset * visualScale);
                    skillShaderParticles.transform.localScale = _shaderScale * visualScale;
                    skillShaderParticles.Play(false);
                }
                var strip = impactOnly && pixelImpactStrip != null ? pixelImpactStrip : pixelStrip;
                StartCoroutine(PlayPixelEffect(GetPixelFrames(strip)));
                return;
            }
            _particle.Play();
            StartCoroutine(DelayAndGotoPool());
        }

        private static Sprite[] GetPixelFrames(Texture2D strip)
        {
            if (PixelFrames.TryGetValue(strip, out var frames)) return frames;

            int width = strip.width / PixelFrameCount;
            frames = new Sprite[PixelFrameCount];
            for (int i = 0; i < frames.Length; i++)
                frames[i] = Sprite.Create(strip, new Rect(width * i, 0, width, strip.height),
                    new Vector2(0.5f, 0.5f), 48f, 0, SpriteMeshType.FullRect);
            PixelFrames.Add(strip, frames);
            return frames;
        }

        private IEnumerator PlayPixelEffect(Sprite[] frames)
        {
            if (pixelDelay > 0f) yield return new WaitForSeconds(pixelDelay);

            _pixelRenderer.enabled = true;
            float elapsed = 0f;
            while (elapsed < pixelDuration)
            {
                int frame = Mathf.Min((int)(elapsed / pixelDuration * frames.Length), frames.Length - 1);
                _pixelRenderer.sprite = frames[frame];
                yield return null;
                elapsed += Time.deltaTime;
            }
            _pixelRenderer.enabled = false;
            while (skillShaderParticles != null && skillShaderParticles.IsAlive(false))
                yield return null;
            PoolManager.Instance.Push(this);
        }

        private IEnumerator DelayAndGotoPool()
        {
            yield return _delaySec;
            PoolManager.Instance.Push(this);
        }
    }
}
