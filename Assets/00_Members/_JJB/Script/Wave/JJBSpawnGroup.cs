using System;
using _KTH._02_Scripts.Data;
using UnityEngine;

namespace _00_Members._JJB.Script.Wave
{
    [Serializable]
    public class JJBSpawnGroup
    {
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField, Min(1)] private int spawnCount = 10;
        [SerializeField, Min(0f)] private float spawnInterval = 1f;
        [SerializeField, Min(0f)] private float groupDelay;
        [SerializeField] private string poolItemName;

        public GameObject EnemyPrefab => enemyPrefab;
        public int SpawnCount => spawnCount;
        public float SpawnInterval => spawnInterval;
        public float GroupDelay => groupDelay;
        public string PoolItemName => poolItemName;
        public bool IsBoss => enemyPrefab != null && enemyPrefab.TryGetComponent(out EnemyFSM fsm) && fsm.Data != null && fsm.Data.Type == EnemyType.Boss;
        
        public JJBSpawnGroup() { }

        public JJBSpawnGroup(GameObject enemyPrefab, string poolItemName, int spawnCount, float spawnInterval, float groupDelay)
        {
            this.enemyPrefab = enemyPrefab;
            this.poolItemName = poolItemName;
            this.spawnCount = spawnCount;
            this.spawnInterval = spawnInterval;
            this.groupDelay = groupDelay;
        }
    }
}