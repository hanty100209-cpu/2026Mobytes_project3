using System;
using System.Collections;
using _00_Scripts.Combat.PoolingSystem;
using _00_Scripts.Combat.PoolingSystem.Data;
using _00_Scripts.Modules;
using _00_Scripts.SO;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _00_Scripts
{
    public class Enemy : MonoBehaviour, IPoolable
    {
        public EnemyData data;
        
        private float duration;
        private Transform[] wayPoints;
        private int _wayPointCount;
        private int _currentIndex;
        private float percent;
        private PoolItemSO poolItem;

        
        public int CurrentIndex => _currentIndex;
        public float Percent => percent;

        private Coroutine coroutine;

        public HealthModule HealthCompo { get; private set; }

        private void Awake()
        {
            HealthCompo = GetComponent<HealthModule>();
            
            poolItem = data.poolItem;
            duration = data.duration;
            HealthCompo.SetHealth(data.health);

            HealthCompo.OnDead += HandleOnDead;
        }

        public void SetUp(Transform[] _wayPoints)
        {
            _wayPointCount = _wayPoints.Length;
            wayPoints = new Transform[_wayPointCount];
            wayPoints = _wayPoints;
            
            transform.position = wayPoints[_currentIndex].position;
            _currentIndex++;
            
            coroutine = StartCoroutine(ProcessTask());
        }

        private IEnumerator ProcessTask()
        {
            while (true)
            {
                yield return StartCoroutine(MoveToB(transform.position, wayPoints[_currentIndex].position));

                if (_currentIndex < wayPoints.Length - 1)
                    _currentIndex++;
                else
                {
                    PoolManager.Instance.Push(this);
                    break;
                }
            }
        }

        private IEnumerator MoveToB(Vector3 start, Vector3 end)
        {
            percent = 0;
            float moveTime = Vector3.Distance(start, end) * duration;

            while (percent < 1f)
            {
                if (Time.time >= slowEndTime)
                    speedMultiplier = 1f;

                percent += Time.deltaTime * speedMultiplier / moveTime;
                transform.position = Vector3.Lerp(start, end, percent);

                yield return null;
            }
        }

        private float speedMultiplier = 1f;
        private float slowEndTime;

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

        public PoolItemSO Item => data.poolItem;
        public GameObject GameObject => gameObject;
        public void ResetItem()
        {
            StopAllCoroutines();
            coroutine = null;

            _currentIndex = 0;
            percent = 0f;

            HealthCompo.SetHealth(data.health);
        }
    }
}