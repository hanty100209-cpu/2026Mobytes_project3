using System;
using System.Collections;
using _KTH.Sample_1._02.Scripts.Data;
using _KTH.Sample_1._02.Scripts.Modules.Pool;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Game.Combat.Enemies
{
    public enum EnemyExitReason { Died, ReachedGoal, Cancelled }

    public class Enemy : MonoBehaviour, IPoolable
    {
        public EnemyData data;
        public ResourceTypeSO goldType;
        public int gold;
        public float speedMultiplier = 1f;

        public int CurrentIndex { get; private set; }
        public float Percent { get; private set; }
        public HealthModule HealthCompo { get; private set; }
        public event Action<Enemy, EnemyExitReason> OnExited;

        private Transform[] wayPoints;
        private float duration;
        private float slowEndTime;
        private bool exited;
        private bool ready;
        private PoolManager ownerPool;

        private void Awake()
        {
            HealthCompo = GetComponent<HealthModule>();
            HealthCompo.OnDead += HandleOnDead;
            ApplyData();
        }

        private void ApplyData()
        {
            duration = data.duration;
            gold = data.gold;
            HealthCompo.SetHealth(data.health);
        }

        public PoolItemSO Item => data.poolItem;
        public GameObject GameObject => gameObject;

        public void ResetItem()
        {
            StopAllCoroutines();
            CurrentIndex = 0;
            Percent = 0f;
            speedMultiplier = 1f;
            slowEndTime = 0f;
            ownerPool = PoolManager.Instance;
            exited = false;
            ready = false;
            ApplyData();
        }

        public void SetUp(Transform[] points)
        {
            wayPoints = points;
            transform.position = wayPoints[0].position;
            CurrentIndex = 1;
            ready = true;
            StartCoroutine(ProcessTask());
        }

        private IEnumerator ProcessTask()
        {
            while (!exited)
            {
                yield return MoveToB(transform.position, wayPoints[CurrentIndex].position);
                if (exited) yield break;
                if (CurrentIndex < wayPoints.Length - 1) CurrentIndex++;
                else
                {
                    Exit(EnemyExitReason.ReachedGoal);
                    yield break;
                }
            }
        }

        private IEnumerator MoveToB(Vector3 start, Vector3 end)
        {
            Percent = 0f;
            float moveTime = Vector3.Distance(start, end) * duration;
            if (moveTime <= 0f)
            {
                Percent = 1f;
                transform.position = end;
                yield break;
            }
            while (Percent < 1f)
            {
                if (Time.time >= slowEndTime) speedMultiplier = 1f;
                Percent += Time.deltaTime * speedMultiplier / moveTime;
                transform.position = Vector3.Lerp(start, end, Percent);
                yield return null;
            }
        }

        public void Slow(float multiplier, float time)
        {
            if (!ready || exited || time <= 0f) return;
            speedMultiplier = Mathf.Min(speedMultiplier, Mathf.Clamp01(multiplier));
            slowEndTime = Mathf.Max(slowEndTime, Time.time + time);
        }

        private void HandleOnDead()
        {
            if (ready) Exit(EnemyExitReason.Died);
        }

        public void Cancel() => Exit(EnemyExitReason.Cancelled);

        private void Exit(EnemyExitReason reason)
        {
            if (exited) return;
            exited = true;
            ready = false;
            StopAllCoroutines();
            OnExited?.Invoke(this, reason);
            if (ownerPool != null) ownerPool.Push(this);
            else gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (HealthCompo != null) HealthCompo.OnDead -= HandleOnDead;
        }
    }
}

