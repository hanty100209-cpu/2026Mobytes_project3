using System.Collections;
using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using _KTH._02_Scripts.CoreLib.Pool;
using UnityEngine;

namespace _KTH._02_Scripts.CoreLib.Effect
{
    public class ProjectileEffect : MonoBehaviour, IPoolable
    {
        [SerializeField] private ParticleSystem head;  
        [SerializeField] private ParticleSystem trail; 
        [SerializeField] private ParticleSystem impact;
        [SerializeField] private Sprite flightSprite;
        [SerializeField] private Sprite[] hitFrames;
        [SerializeField] private Vector2 launchOffset;

        [SerializeField] private float speed = 30f;
        [SerializeField] private float maxTravelTime = 0.18f;
        [SerializeField] private float arcHeight;      

        [SerializeField] private float trailSpacing = 0.08f;           
        [SerializeField] private Vector2 trailSize = new(0.12f, 0.2f); 
        [SerializeField] private float trailJitter;                    

        [SerializeField] private float returnDelay = 0.5f; 

        [field: SerializeField] public PoolItemSO Item { get; private set; }
        public GameObject GameObject => gameObject;
        public bool UsesPixelVisual => flightSprite != null;
        private SpriteRenderer pixelRenderer;

        private void Awake()
        {
            if (flightSprite == null) return;

            var headRenderer = head.GetComponent<ParticleSystemRenderer>();
            pixelRenderer = gameObject.AddComponent<SpriteRenderer>();
            pixelRenderer.sortingLayerID = headRenderer.sortingLayerID;
            pixelRenderer.sortingOrder = headRenderer.sortingOrder;
            pixelRenderer.enabled = false;
        }

        public void ResetItem()
        {
            StopAllCoroutines();
            head.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            trail.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            impact.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (pixelRenderer != null) pixelRenderer.enabled = false;
        }

        public void Launch(Transform origin, Vector3 target, float visualDelay = 0f)
        {
            StartCoroutine(FlyRoutine(origin, target, visualDelay));
        }

        private IEnumerator FlyRoutine(Transform origin, Vector3 target, float visualDelay)
        {
            if (visualDelay > 0f) yield return new WaitForSeconds(visualDelay);
            if (origin == null)
            {
                PoolManager.Instance?.Push(this);
                yield break;
            }

            Vector3 start = origin.TransformPoint(launchOffset);
            target.z = start.z;
            transform.position = start;

            float travelTime = Mathf.Min(Vector3.Distance(start, target) / speed, maxTravelTime);
            if (UsesPixelVisual && travelTime > 0f)
                travelTime = Mathf.Clamp(Vector3.Distance(start, target) / speed, 0.14f, 0.28f);

            if (pixelRenderer != null)
            {
                LookAt(target - start);
                pixelRenderer.sprite = flightSprite;
                pixelRenderer.enabled = true;
            }
            else
            {
                head.Play();
                trail.Play();
            }

            Vector3 prev = start;
            float trailDistance = 0f;
            float timer = 0f;
            while (timer < travelTime)
            {
                yield return null;
                timer += Time.deltaTime;
                float t = Mathf.Clamp01(timer / travelTime);

                Vector3 pos = Vector3.Lerp(start, target, t);
                pos.y += arcHeight * 4f * t * (1f - t); 

                LookAt(pos - prev);
                transform.position = pos;

                if (pixelRenderer == null)
                {
                    float step = Vector3.Distance(prev, pos);
                    trailDistance += step;
                    while (trailDistance >= trailSpacing)
                    {
                        trailDistance -= trailSpacing;
                        EmitTrail(Vector3.Lerp(pos, prev, trailDistance / step));
                    }
                }

                prev = pos;
            }

            transform.position = target;
            head.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            float remainingDelay = returnDelay;
            if (pixelRenderer != null && hitFrames != null && hitFrames.Length > 0)
            {
                const float frameTime = 1f / 30f;
                foreach (var frame in hitFrames)
                {
                    pixelRenderer.sprite = frame;
                    yield return new WaitForSeconds(frameTime);
                }
                pixelRenderer.enabled = false;
                remainingDelay = Mathf.Max(0f, returnDelay - hitFrames.Length * frameTime);
            }
            else
            {
                if (pixelRenderer != null) pixelRenderer.enabled = false;
                impact.Play();
            }

            yield return new WaitForSeconds(remainingDelay);
            PoolManager.Instance.Push(this);
        }

        private void LookAt(Vector3 dir)
        {
            if (dir.sqrMagnitude < 0.000001f) return;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void EmitTrail(Vector3 position)
        {
            var emit = new ParticleSystem.EmitParams
            {
                position = position,
                applyShapeToPosition = false,
                startSize = Random.Range(trailSize.x, trailSize.y),
                velocity = Random.insideUnitCircle * trailJitter
            };
            trail.Emit(emit, 1);
        }
    }
}
