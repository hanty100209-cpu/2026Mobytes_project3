using System;
using System.Collections.Generic;
using _KTH.Sample_1._02.Scripts.Data;
using _KTH.Sample_1._02.Scripts.Game.Combat;
using _KTH.Sample_1._02.Scripts.Game.Combat.Enemies;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Game
{
    public class WaveManager : MonoBehaviour
    {
        public event Action OnWaveChanged;
        public event Action<int> OnAliveCountChanged;
        public event Action<int> OnRemainingCountChanged;
        public event Action OnWaveCompleted;
        public event Action OnAllWavesCompleted;

        public WaveData[] waves;
        public int CurrentWave { get; private set; }
        public int AliveCount => alive.Count;
        public int RemainingCount { get; private set; }
        public int aliveCount => AliveCount; // 기존 UI 호환
        public bool CanStartWave => initialized && !running && !stopped &&
            !completed && waves != null && CurrentWave < waves.Length;

        private readonly HashSet<Enemy> alive = new();
        private EnemySpawner spawner;
        private ResourceManager resources;
        private PlayerHealthSystem playerHealth;
        private bool initialized;
        private bool running;
        private bool spawnCompleted;
        private bool stopped;
        private bool completed;

        public void Initialize(EnemySpawner source, ResourceManager economy, PlayerHealthSystem health)
        {
            if (initialized) return;
            spawner = source;
            resources = economy;
            playerHealth = health;
            spawner.OnEnemySpawned += RegisterEnemy;
            spawner.OnSpawnCompleted += HandleSpawnCompleted;
            spawner.OnSpawnFailed += HandleSpawnFailed;
            initialized = true;
        }

        public void StartWave()
        {
            if (!CanStartWave) return;
            var data = waves[CurrentWave];
            long total = 0;
            if (data == null || data.spawnGroups == null)
            {
                HandleSpawnFailed("웨이브 데이터가 없습니다.");
                return;
            }
            foreach (var group in data.spawnGroups)
            {
                if (group == null || group.count < 0)
                {
                    HandleSpawnFailed("소환 그룹 수량이 잘못되었습니다.");
                    return;
                }
                total += group.count;
            }
            if (total > int.MaxValue)
            {
                HandleSpawnFailed("전체 적 수가 허용 범위를 초과했습니다.");
                return;
            }
            running = true;
            spawnCompleted = false;
            RemainingCount = (int)total;
            OnRemainingCountChanged?.Invoke(RemainingCount);
            if (!spawner.StartWave(data))
            {
                running = false;
                RemainingCount = 0;
                OnRemainingCountChanged?.Invoke(RemainingCount);
            }
        }

        private void RegisterEnemy(Enemy enemy)
        {
            if (!running || !alive.Add(enemy)) return;
            enemy.OnExited += HandleEnemyExited;
            OnAliveCountChanged?.Invoke(AliveCount);
        }

        private void HandleEnemyExited(Enemy enemy, EnemyExitReason reason)
        {
            if (!alive.Remove(enemy)) return;
            enemy.OnExited -= HandleEnemyExited;
            if (reason == EnemyExitReason.Died || reason == EnemyExitReason.ReachedGoal)
                RemainingCount--;
            if (reason == EnemyExitReason.Died)
                resources.AddResource(enemy.goldType, enemy.gold);
            else if (reason == EnemyExitReason.ReachedGoal)
                playerHealth.TakeDamage(enemy.HealthCompo.CurrentHP);

            OnAliveCountChanged?.Invoke(AliveCount);
            OnRemainingCountChanged?.Invoke(RemainingCount);
            CheckCompleted();
        }

        private void HandleSpawnCompleted()
        {
            if (!running) return;
            spawnCompleted = true;
            CheckCompleted();
        }

        private void HandleSpawnFailed(string message)
        {
            Debug.LogError(message, this);
            StopWave(); // 잘못된 풀을 빈 웨이브 완료로 취급하지 않는다.
        }

        private void CheckCompleted()
        {
            if (!running || !spawnCompleted || AliveCount != 0 || RemainingCount != 0) return;
            if (playerHealth.Health <= 0) return;

            running = false;
            if (CurrentWave + 1 >= waves.Length)
            {
                completed = true;
                OnWaveCompleted?.Invoke();
                OnAllWavesCompleted?.Invoke();
                return;
            }
            CurrentWave++;
            OnWaveChanged?.Invoke();
            OnWaveCompleted?.Invoke();
        }

        public void StopWave()
        {
            stopped = true;
            running = false;
            if (spawner != null) spawner.StopSpawning();

            var remaining = new List<Enemy>(alive);
            alive.Clear();
            foreach (var enemy in remaining)
            {
                if (enemy == null) continue;
                enemy.OnExited -= HandleEnemyExited;
                enemy.Cancel(); // 사망 보상/기지 피해 없이 반환
            }
            RemainingCount = 0;
            OnAliveCountChanged?.Invoke(0);
            OnRemainingCountChanged?.Invoke(0);
        }

        private void OnDestroy()
        {
            StopWave();
            if (spawner == null) return;
            spawner.OnEnemySpawned -= RegisterEnemy;
            spawner.OnSpawnCompleted -= HandleSpawnCompleted;
            spawner.OnSpawnFailed -= HandleSpawnFailed;
        }
    }
}


