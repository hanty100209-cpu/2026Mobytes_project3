using System;
using _00_Scripts.SO;
using CoreLib;
using UnityEngine;

namespace _00_Scripts
{
    public class WaveManager : MonoSingleton<WaveManager>
    {
        public static WaveManager Instance;

        public event Action OnWaveChanged;

        public int CurrentWave { get; private set; }
        public bool isWaveStarted;
        public WaveData[] waves;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;

            else
                Destroy(gameObject);
        }
        
        private void Start()
        {
            OnWaveChanged?.Invoke();
        }

        public void AddSpawnLevel()
        {
            CurrentWave++;
            OnWaveChanged?.Invoke();
        }

        public WaveData GetWaveData()
        {
            return waves[CurrentWave];
        }
        
        public SpawnGroup[] GetSpawnData()
        {
            if (waves.Length <= CurrentWave) return null;
            return waves[CurrentWave].spawnGroups;
        }
    }
}