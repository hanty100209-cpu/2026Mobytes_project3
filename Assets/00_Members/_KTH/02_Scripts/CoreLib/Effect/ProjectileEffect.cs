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

        [SerializeField] private float speed = 30f;
        [SerializeField] private float maxTravelTime = 0.18f;
        [SerializeField] private float arcHeight;      

        [SerializeField] private float trailSpacing = 0.08f;           
        [SerializeField] private Vector2 trailSize = new(0.12f, 0.2f); 
        [SerializeField] private float trailJitter;                    

        [SerializeField] private float returnDelay = 0.5f; 

        [field: SerializeField] public PoolItemSO Item { get; private set; }
        public GameObject GameObject => gameObject;

        public void ResetItem()
        {
            StopAllCoroutines();
            head.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            trail.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            impact.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void Launch(Vector3 start, Vector3 target)
        {
            StartCoroutine(FlyRoutine(start, target));
        }

        private IEnumerator FlyRoutine(Vector3 start, Vector3 target)
        {
            target.z = start.z;
            transform.position = start;

            float travelTime = Mathf.Min(Vector3.Distance(start, target) / speed, maxTravelTime);

            head.Play();
            trail.Play();

            Vector3 prev = start;
            float trailDistance = 0f;
            float timer = 0f;
            while (timer < travelTime)
            {
                timer += Time.deltaTime;
                float t = Mathf.Clamp01(timer / travelTime);

                Vector3 pos = Vector3.Lerp(start, target, t);
                pos.y += arcHeight * 4f * t * (1f - t); 

                LookAt(pos - prev);
                transform.position = pos;

                float step = Vector3.Distance(prev, pos);
                trailDistance += step;
                while (trailDistance >= trailSpacing)
                {
                    trailDistance -= trailSpacing;
                    EmitTrail(Vector3.Lerp(pos, prev, trailDistance / step)); 
                }

                prev = pos;
                yield return null;
            }

            transform.position = target;
            head.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            impact.Play();

            yield return new WaitForSeconds(returnDelay);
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
