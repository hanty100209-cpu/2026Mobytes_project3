using _00_Members._JJB.Script.Wave;
using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using System;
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

        private void OnEnable()
        {
            JJBWaveManager.Instance.SpawnRequested += SpawnEnemy;
        }

        private void OnDisable()
        {
            JJBWaveManager.Instance.SpawnRequested -= SpawnEnemy;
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
