using _00_Members._JJB.Script.Wave;
using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using System;
using _KTH._02_Scripts.Data;
using UnityEngine;

namespace _00_Members._JJB.Script
{
    public class JJBEnemySpawner : MonoBehaviour
    {
        public event Action EnemyKilled;

        [Header("Spawn Settings")]
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private Transform bossSpawnPoint;
        [SerializeField] private Transform tower;

        private int nextLane;
        private EnemyData scaledData;

        private void OnEnable()
        {
            JJBWaveManager.Instance.SpawnRequested += SpawnEnemy;
        }

        private void OnDisable()
        {
            JJBWaveManager.Instance.SpawnRequested -= SpawnEnemy;
        }
        
        private void OnDestroy()
        {
            if (scaledData != null)
                Destroy(scaledData);
        }

        private void SpawnEnemy(JJBSpawnGroup group)
        {
            if (group == null || group.EnemyPrefab == null || tower == null)
            {
                JJBWaveManager.Instance.NotifyEnemyRemoved();
                return;
            }
            
            Transform spawnPoint = GetSpawnPoint(group);

            if (spawnPoint == null)
            {
                JJBWaveManager.Instance.NotifyEnemyRemoved();
                return;
            }

            EnemyFSM enemy = PoolManager.Instance.Pop(group.PoolItemName, spawnPoint.position) as EnemyFSM;

            if (enemy == null)
            {
                JJBWaveManager.Instance.NotifyEnemyRemoved();
                return;
            }

            enemy.Setup(tower, HandleEnemyKilled);
            
            if (group.StatMultiplier > 1f)
            {
                ApplyStatMultiplier(enemy, group.StatMultiplier);
            }
        }
        
        private void ApplyStatMultiplier(EnemyFSM enemy, float multiplier)
        {
            if (enemy.Data == null) return;

            if (enemy.HealthCompo != null)
            {
                int scaledHp = Mathf.Max(1, Mathf.RoundToInt(enemy.Data.HP * multiplier));
                enemy.HealthCompo.SetHealth(scaledHp);
            }

            if (enemy.AttackCompo != null)
            {
                if (scaledData == null)
                    scaledData = ScriptableObject.CreateInstance<EnemyData>();

                scaledData.Damage = Mathf.Max(1, Mathf.RoundToInt(enemy.Data.Damage * multiplier));
                scaledData.AttackCool = enemy.Data.AttackCool;
                scaledData.AttackRange = enemy.Data.AttackRange;
                scaledData.AttackEffect = enemy.Data.AttackEffect;
                enemy.AttackCompo.SetDefault(scaledData);
            }
        }
        
        private Transform GetSpawnPoint(JJBSpawnGroup group)
        {
            if (group.IsBoss && bossSpawnPoint != null)
            {
                return bossSpawnPoint;
            }

            if (spawnPoints == null || spawnPoints.Length == 0)
            {
                return null;
            }

            var point = spawnPoints[nextLane];
            nextLane = (nextLane + 1) % spawnPoints.Length;
            return point;
        }

        private void HandleEnemyKilled()
        {
            JJBWaveManager.Instance.NotifyEnemyRemoved();
            EnemyKilled?.Invoke();
        }
    }
}
