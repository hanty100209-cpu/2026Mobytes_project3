using System;
using System.Collections;
using UnityEngine;

namespace _JJB.Script
{
    public class JJBWaveManager : MonoBehaviour
    {
        [SerializeField] private JJBWaveData[] waves = new JJBWaveData[5];
        [SerializeField, Min(0f)] private float restDuration = 5f;

        public event Action<JJBSpawnGroup> SpawnRequested;
        public event Action<int> WaveStarted;
        public event Action<int> WaveEnded;
        public event Action RestStarted;
        public event Action AllWavesCompleted;

        private Coroutine waveRoutine;
        private int aliveEnemyCount;

        public int CurrentWaveNumber { get; private set; }
        public bool IsResting { get; private set; }

        public void StartWaves()
        {
            if (waveRoutine != null || waves.Length == 0)
                return;

            if (SpawnRequested == null)
                return;

            waveRoutine = StartCoroutine(RunWaves());
        }

        public void NotifyEnemyRemoved()
        {
            if (aliveEnemyCount > 0)
                aliveEnemyCount--;
        }

        private IEnumerator RunWaves()
        {
            for (int i = 0; i < waves.Length; i++)
            {
                CurrentWaveNumber = i + 1;
                WaveStarted?.Invoke(CurrentWaveNumber);

                yield return RunWave(waves[i]);
                yield return new WaitUntil(() => aliveEnemyCount == 0);

                WaveEnded?.Invoke(CurrentWaveNumber);

                if (i < waves.Length - 1)
                    yield return RunRest();
            }

            AllWavesCompleted?.Invoke();
            waveRoutine = null;
        }

        private IEnumerator RunWave(JJBWaveData jjbWave)
        {
            foreach (JJBSpawnGroup group in jjbWave.SpawnGroups)
            {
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

        private IEnumerator RunRest()
        {
            IsResting = true;
            RestStarted?.Invoke();

            yield return new WaitForSeconds(restDuration);

            IsResting = false;
        }
    }
}
