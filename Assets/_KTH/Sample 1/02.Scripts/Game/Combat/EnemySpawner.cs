using System;
using System.Collections;
using _KTH.Sample_1._02.Scripts.Data;
using _KTH.Sample_1._02.Scripts.Game.Combat.Enemies;
using _KTH.Sample_1._02.Scripts.Modules.Pool;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Game.Combat
{
    public class EnemySpawner : MonoBehaviour
    {
        public event Action<Enemy> OnEnemySpawned;
        public event Action OnSpawnCompleted;
        public event Action<string> OnSpawnFailed;

        [SerializeField] private Transform[] _wayPoints;
        public int SpawnedCount { get; private set; }
        public int TotalCount { get; private set; }
        public bool IsSpawning { get; private set; }

        public bool StartWave(WaveData data)
        {
            if (IsSpawning || !isActiveAndEnabled) return false;
            if (!Validate(data))
            {
                OnSpawnFailed?.Invoke("웨이브 데이터 또는 적 이동 경로 설정이 잘못되었습니다.");
                return false;
            }
            SpawnedCount = 0;
            TotalCount = 0;
            foreach (var group in data.spawnGroups) TotalCount += group.count;
            IsSpawning = true;
            StartCoroutine(SpawnWave(data));
            return true;
        }

        private bool Validate(WaveData data)
        {
            if (data == null || data.spawnGroups == null) return false;
            if (_wayPoints == null || _wayPoints.Length < 2) return false;
            foreach (var point in _wayPoints)
                if (point == null) return false;
            long total = 0;
            foreach (var group in data.spawnGroups)
            {
                if (group == null || group.enemyData == null ||
                    group.enemyData.poolItem == null || group.count < 0 ||
                    group.spawnInterval < 0f || group.delayBeforeGroup < 0f) return false;
                total += group.count;
            }
            return total <= int.MaxValue;
        }

        private IEnumerator SpawnWave(WaveData data)
        {
            foreach (var group in data.spawnGroups)
            {
                if (group.delayBeforeGroup > 0f)
                    yield return new WaitForSeconds(group.delayBeforeGroup);

                for (int i = 0; i < group.count; i++)
                {
                    if (i > 0 && group.spawnInterval > 0f)
                        yield return new WaitForSeconds(group.spawnInterval);
                    if (!IsSpawning) yield break;

                    var enemy = PoolManager.Instance.Pop(group.enemyData.poolItem.ItemName) as Enemy;
                    if (enemy == null)
                    {
                        IsSpawning = false;
                        OnSpawnFailed?.Invoke("적 풀을 찾지 못했거나 풀 객체가 Enemy가 아닙니다.");
                        yield break;
                    }

                    OnEnemySpawned?.Invoke(enemy);
                    if (!IsSpawning)
                    {
                        enemy.Cancel();
                        yield break;
                    }
                    enemy.SetUp(_wayPoints);
                    SpawnedCount++;
                }
            }
            IsSpawning = false;
            OnSpawnCompleted?.Invoke();
        }

        public void StopSpawning()
        {
            IsSpawning = false;
            StopAllCoroutines();
        }

        private void OnDisable() => StopSpawning();
    }
}

