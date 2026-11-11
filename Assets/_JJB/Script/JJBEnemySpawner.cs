using System.Collections;
using UnityEngine;

namespace _JJB.Script
{
    public class JJBEnemySpawner : MonoBehaviour
    {
        [SerializeField] private EnemyFSM enemyPrefab;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private Transform tower;
        [SerializeField] private float spawnDelay;
        [SerializeField] private int spawnEnemyCount;
        
        private bool isSpawning;
        
        public void SpawnEnemies()
        {
            if (isSpawning)
                return;

            StartCoroutine(SpawnEnemiesCoroutine());
        }
        
        public IEnumerator SpawnEnemiesCoroutine()
        {
            isSpawning = true;
            
            if (enemyPrefab == null || spawnPoints == null ||
                spawnPoints.Length == 0 || tower == null)
                yield break;

            for (int i = 0; i < spawnEnemyCount; i++)
            {
                Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
                EnemyFSM enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
                enemy.Setup(tower);
                if (i < spawnEnemyCount - 1)
                    yield return new WaitForSeconds(spawnDelay);
            }
            
            isSpawning = false;
        }
    }
}