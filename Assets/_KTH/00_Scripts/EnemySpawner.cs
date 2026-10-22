using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _00_Scripts
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private Enemy enemyPrefab;
        [SerializeField] private Transform[] _wayPoints;
        [SerializeField] private float _spawnTimer = 1;

        private void Start()
        {
            SpawnTask().Forget();
        }

        private async UniTask SpawnTask()
        {
            while (true)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(_spawnTimer));
                Enemy enemy = Instantiate(enemyPrefab);
                enemy.SetUp(_wayPoints);
            }
        }
    }
}