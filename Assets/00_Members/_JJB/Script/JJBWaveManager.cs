using System;
using System.Collections;
using UnityEngine;

namespace _JJB.Script
{
    public class JJBWaveManager : MonoBehaviour
    {
        [SerializeField] private JJBWaveData[] waves = new JJBWaveData[5];

        public event Action<JJBSpawnGroup> SpawnRequested;
        public event Action<bool> WaveCompleted;

        private int waveIndex;
        private int aliveEnemyCount;
        private bool isRunning;

        public int CurrentWaveNumber => waveIndex + 1;

        public void StartWave()
        {
            if (isRunning || waveIndex >= waves.Length)
                return;

            if (waves[waveIndex] == null || SpawnRequested == null)
                return;

            isRunning = true;
            StartCoroutine(RunCurrentWave());
        }

        public void NotifyEnemyRemoved()
        {
            if (aliveEnemyCount > 0)
                aliveEnemyCount--;
        }

        private IEnumerator RunCurrentWave()
        {
            yield return SpawnWave(waves[waveIndex]);
            yield return new WaitUntil(() => aliveEnemyCount == 0);

            bool isLastWave = waveIndex == waves.Length - 1;

            waveIndex++;
            isRunning = false;

            WaveCompleted?.Invoke(isLastWave);
        }

        private IEnumerator SpawnWave(JJBWaveData wave)
        {
            foreach (JJBSpawnGroup group in wave.SpawnGroups)
            {
                if (group == null)
                    continue;
                
                yield return new WaitForSeconds(group.GroupDelay);

                for (int i = 0; i < group.SpawnCount; i++)
                {
                    aliveEnemyCount++;
                    SpawnRequested?.Invoke(group);

                    if (i < group.SpawnCount - 1)
                        yield return new WaitForSeconds(group.SpawnInterval);
                }
            }
        }
    }
}
