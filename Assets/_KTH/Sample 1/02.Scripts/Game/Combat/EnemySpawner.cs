using System.Collections;
using _KTH.Sample_1._02.Scripts.Data;
using _KTH.Sample_1._02.Scripts.Game.Combat.Enemies;
using _KTH.Sample_1._02.Scripts.Modules.Pool;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Game.Combat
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
                var group = WaveManager.Instance.GetSpawnData();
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
                var enemy = PoolManager.Instance.Pop(enemyPoolName) as Enemy;
                enemy?.SetUp(_wayPoints);
                count--;
            }
        }
    }
}