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
        [SerializeField] private bool isBoss;
        
        [NonSerialized] private float statMultiplier = 1f;

        public GameObject EnemyPrefab => enemyPrefab;
        public int SpawnCount => spawnCount;
        public float SpawnInterval => spawnInterval;
        public float GroupDelay => groupDelay;
        public string PoolItemName => poolItemName;
        public bool IsBoss => isBoss || (enemyPrefab != null && enemyPrefab.TryGetComponent(out EnemyFSM enemy) && enemy.IsBoss);
        public float StatMultiplier => statMultiplier <= 0f ? 1f : statMultiplier;
        
        public JJBSpawnGroup() { }

        public JJBSpawnGroup(GameObject enemyPrefab, int spawnCount, float spawnInterval, float groupDelay, string poolItemName, bool isBoss = false, float statMultiplier = 1f)
        {
            this.enemyPrefab = enemyPrefab;
            this.spawnCount = spawnCount;
            this.spawnInterval = spawnInterval;
            this.groupDelay = groupDelay;
            this.poolItemName = poolItemName;
            this.isBoss = isBoss;
            this.statMultiplier = statMultiplier;
        }
    }
}