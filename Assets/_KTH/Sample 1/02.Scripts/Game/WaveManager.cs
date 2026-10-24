using System;
using _KTH.Sample_1._02.Scripts.CoreLib;
using _KTH.Sample_1._02.Scripts.Data;

namespace _KTH.Sample_1._02.Scripts.Game
{
    public class WaveManager : MonoSingleton<WaveManager>
    {
        public static WaveManager Instance;
        public bool isWaveStarted;
        public WaveData[] waves;

        public int CurrentWave { get; private set; }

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

        public event Action OnWaveChanged;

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