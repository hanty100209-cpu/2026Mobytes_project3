using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using _JJB.Script;
using _KTH._02_Scripts.CoreLib.Pool;
using UnityEngine;

namespace _00_Members._JJB.Script
{
    public class JJBEnemySpawner : MonoBehaviour
    {
        public event System.Action EnemyKilled;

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
            EnemyFSM enemy = PoolManager.Instance.Pop(group.PoolItemName, spawnPoint.position) as EnemyFSM;
            
            if (enemy == null)
            {
                waveManager.NotifyEnemyRemoved();
                   return;
            }

            enemy.Setup(tower, HandleEnemyKilled);
        }

        private void HandleEnemyKilled()
        {
            waveManager.NotifyEnemyRemoved();
            EnemyKilled?.Invoke();
        }
    }
}
