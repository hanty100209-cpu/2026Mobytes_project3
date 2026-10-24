using System;
using System.Collections;
using _00_Scripts.Combat.PoolingSystem;
using _00_Scripts.SO;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _00_Scripts
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private Transform[] _wayPoints;
        [SerializeField] private float _spawnTimer = 1;
        
        private int count;
        private WaveData data;
        private string enemyPoolName;

        private int index;

        private void Start()
        {
            StartWave();
        }

        public void StartWave()
        {
            if (WaveManager.Instance.isWaveStarted) return;

            data = WaveManager.Instance.GetWaveData();
            StartCoroutine(WaveCoroutine());
        }

        private IEnumerator WaveCoroutine()
        {
            WaveManager.Instance.isWaveStarted = true;
            
            while (index <= data.spawnGroups.Length - 1)
            {
                SpawnGroup[] group = WaveManager.Instance.GetSpawnData();
                SetSpawner(group[index]);
                yield return StartCoroutine(SpawnTask());
                yield return new WaitForSeconds(group[index].delayBeforeGroup);
                index++;
            }
            
            WaveManager.Instance.isWaveStarted = false;
        }

        public void SetSpawner(SpawnGroup data)
        {
            enemyPoolName = data.enemyData.poolItem.ItemName;
            count = data.count;
            _spawnTimer = data.spawnInterval;
        }

        private IEnumerator SpawnTask()
        {
            while (count > 0)
            {
                yield return new WaitForSeconds(_spawnTimer);
                Enemy enemy = PoolManager.Instance.Pop(enemyPoolName) as Enemy;
                enemy?.SetUp(_wayPoints);
                count--;
            }
        }
    }
}