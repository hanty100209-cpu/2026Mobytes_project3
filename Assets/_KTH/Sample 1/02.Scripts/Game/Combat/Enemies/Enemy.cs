using System.Collections;
using _KTH.Sample_1._02.Scripts.Data;
using _KTH.Sample_1._02.Scripts.Modules.Pool;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Game.Combat.Enemies
{
    public class Enemy : MonoBehaviour, IPoolable
    {
        public EnemyData data;
        private int _wayPointCount;

        private Coroutine coroutine;

        private float duration;
        private PoolItemSO poolItem;
        private float slowEndTime;

        private float speedMultiplier = 1f;
        private Transform[] wayPoints;


        public int CurrentIndex { get; private set; }

        public float Percent { get; private set; }

        public HealthModule HealthCompo { get; private set; }

        private void Awake()
        {
            HealthCompo = GetComponent<HealthModule>();

            poolItem = data.poolItem;
            duration = data.duration;
            HealthCompo.SetHealth(data.health);

            HealthCompo.OnDead += HandleOnDead;
        }

        public PoolItemSO Item => data.poolItem;
        public GameObject GameObject => gameObject;

        public void ResetItem()
        {
            StopAllCoroutines();
            coroutine = null;

            CurrentIndex = 0;
            Percent = 0f;

            HealthCompo.SetHealth(data.health);
        }

        public void SetUp(Transform[] _wayPoints)
        {
            _wayPointCount = _wayPoints.Length;
            wayPoints = new Transform[_wayPointCount];
            wayPoints = _wayPoints;

            transform.position = wayPoints[CurrentIndex].position;
            CurrentIndex++;

            coroutine = StartCoroutine(ProcessTask());
        }

        private IEnumerator ProcessTask()
        {
            while (true)
            {
                yield return StartCoroutine(MoveToB(transform.position, wayPoints[CurrentIndex].position));

                if (CurrentIndex < wayPoints.Length - 1)
                {
                    CurrentIndex++;
                }
                else
                {
                    PoolManager.Instance.Push(this);
                    break;
                }
            }
        }

        private IEnumerator MoveToB(Vector3 start, Vector3 end)
        {
            Percent = 0;
            var moveTime = Vector3.Distance(start, end) * duration;

            while (Percent < 1f)
            {
                if (Time.time >= slowEndTime)
                    speedMultiplier = 1f;

                Percent += Time.deltaTime * speedMultiplier / moveTime;
                transform.position = Vector3.Lerp(start, end, Percent);

                yield return null;
            }
        }

        public void Slow(float multiplier, float time)
        {
            multiplier = Mathf.Clamp01(multiplier);

            // 중첩 시 더 강한 감속을 유지하고 시간을 갱신
            speedMultiplier = Mathf.Min(speedMultiplier, multiplier);
            slowEndTime = Mathf.Max(slowEndTime, Time.time + time);
        }

        private void HandleOnDead()
        {
            coroutine = null;
            PoolManager.Instance.Push(this);
        }
    }
}