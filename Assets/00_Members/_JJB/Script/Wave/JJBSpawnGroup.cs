using System;
using UnityEngine;

namespace _JJB.Script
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
    }
}