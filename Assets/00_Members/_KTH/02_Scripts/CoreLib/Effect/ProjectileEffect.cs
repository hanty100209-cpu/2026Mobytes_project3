using System.Collections;
using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using _KTH._02_Scripts.CoreLib.Pool;
using UnityEngine;

namespace _KTH._02_Scripts.CoreLib.Effect
{
    // 원거리 평타 투사체: 시작점 → 타겟까지 날아간 뒤 착탄 이펙트를 재생하고 풀로 돌아간다.
    // (보여주기용. 데미지는 UnitAttackBase에서 바로 들어감)
    public class ProjectileEffect : MonoBehaviour, IPoolable
    {
        [SerializeField] private ParticleSystem head;   // 날아가는 본체
        [SerializeField] private ParticleSystem trail;  // 꼬리
        [SerializeField] private ParticleSystem impact; // 착탄

        [SerializeField] private float speed = 30f;
        [SerializeField] private float maxTravelTime = 0.18f;
        [SerializeField] private float arcHeight;       // 0이면 직선, 크면 포물선

        [SerializeField] private float trailSpacing = 0.08f;           // 꼬리 입자 간격
        [SerializeField] private Vector2 trailSize = new(0.12f, 0.2f); // 꼬리 입자 크기 (최소, 최대)
        [SerializeField] private float trailJitter;                    // 꼬리 입자가 흩어지는 정도

        [SerializeField] private float returnDelay = 0.5f; // 착탄 후 풀로 돌아가기까지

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

            // 거리가 멀어도 maxTravelTime 안에 도착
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
                pos.y += arcHeight * 4f * t * (1f - t); // 포물선

                LookAt(pos - prev);
                transform.position = pos;

                // 이동한 거리가 trailSpacing만큼 쌓일 때마다 꼬리 입자 하나
                float step = Vector3.Distance(prev, pos);
                trailDistance += step;
                while (trailDistance >= trailSpacing)
                {
                    trailDistance -= trailSpacing;
                    EmitTrail(Vector3.Lerp(pos, prev, trailDistance / step)); // 이번 프레임 이동 구간 안에 고르게 찍음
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
