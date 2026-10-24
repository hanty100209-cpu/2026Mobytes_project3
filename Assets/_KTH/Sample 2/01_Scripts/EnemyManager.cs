using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _KTH.Sample_2._01_Scripts
{
    public class EnemyManager : MonoBehaviour
    {
        public static EnemyManager Instance;

        // 10초마다 spawnPoint에서 한 번에 10개 생성
        public Transform enemyPref;
        [SerializeField] private List<Transform> SpawnPoints;

        private int _remainEnemy;

        private Vector3 _spawnPos;
        private float _spawnTimer = 5f;

        private EnemyState _state;

        public float WaveTimer { get; private set; } = 5f;

        public int Wave { get; private set; }

        private void Awake()
        {
            if (Instance == null)
                Instance = this;

            else
                Destroy(gameObject);
        }

        private void Start()
        {
            _state = EnemyState.WaitingWave;
        }

        private void Update()
        {
            switch (_state)
            {
                case EnemyState.WaitingWave:
                    WaveTimer -= Time.deltaTime;
                    if (WaveTimer < 0)
                        SpawnWave();
                    break;
                case EnemyState.Spawning:
                    if (_remainEnemy > 0)
                    {
                        _spawnTimer -= Time.deltaTime;
                        if (_spawnTimer < 0)
                        {
                            _spawnTimer = Random.Range(0.1f, 0.4f);
                            CreateEnemy();
                            _remainEnemy--;
                        }
                    }
                    else
                    {
                        _state = EnemyState.WaitingWave;
                    }

                    break;
            }
        }

        public event Action<int> OnNextwave;

        private void SpawnWave()
        {
            _spawnPos = SpawnPoints[Random.Range(0, SpawnPoints.Count)].position;
            _remainEnemy = Wave * Wave + 5;
            WaveTimer = 10;
            Wave++;
            _state = EnemyState.Spawning;

            SoundManager.Instance.PlaySound(SoundType.EnemyWaveStarting);
            OnNextwave?.Invoke(Wave);
        }

        private void CreateEnemy()
        {
            var enemy = Instantiate(enemyPref, transform);
            enemy.position = (Vector2)_spawnPos + Random.insideUnitCircle * 5;
        }
    }

    public enum EnemyState
    {
        WaitingWave,
        Spawning
    }
}