using System.Collections;
using UnityEngine;

namespace _JJB.Script
{
    public class JJBEnemySpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private Transform tower;
        
        private JJBWaveManager waveManager;
        
        private void Awake()
        {
            waveManager = GetComponent<JJBWaveManager>();
        }

        private void OnEnable()
        {
            waveManager.SpawnRequested += SpawnEnemy;
        }

        private void OnDisable()
        {
            waveManager.SpawnRequested -= SpawnEnemy;
        }

        private void SpawnEnemy(JJBSpawnGroup group)
        {
            if (group == null ||
                group.EnemyPrefab == null ||
                spawnPoints == null ||
                spawnPoints.Length == 0 ||
                tower == null)
            {
                waveManager.NotifyEnemyRemoved();
                return;
            }
            
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            GameObject enemyObject = Instantiate(group.EnemyPrefab, spawnPoint.position, Quaternion.identity);
            
            if (enemyObject.TryGetComponent(out EnemyFSM enemy))
            {
                enemy.Setup(tower);
            }
            else
            {
                Destroy(enemyObject);
                waveManager.NotifyEnemyRemoved();
                Debug.LogError("EnemyFSM이 프리팹에 없습니다.");
            }
        }
    }
}