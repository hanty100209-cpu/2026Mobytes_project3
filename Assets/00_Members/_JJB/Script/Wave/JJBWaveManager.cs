using System;
using System.Collections;
using System.Collections.Generic;
using _JJB.Script;
using _KTH._02_Scripts.CoreLib;
using _KTH._02_Scripts.Loading;
using UnityEngine;

namespace _00_Members._JJB.Script
{
    public class JJBWaveManager : MonoSingleton<JJBWaveManager>
    {
        [Header("Stage Settings")]
        [SerializeField] private StageData[] stages = new StageData[4];

        public event Action<JJBSpawnGroup> SpawnRequested;
        public event Action<JJBWaveData, Action> OnWaveStarted;
        public event Action<int, int> OnWaveCleared;
        public event Action<bool> WaveCompleted;

        private int stageIndex;
        private int waveIndex;

        private int aliveEnemyCount;
        private bool isRunning;

        public int CurrentStageNumber => stageIndex + 1;
        public int CurrentWaveNumber => waveIndex + 1;
        public int TotalWaveNumber => stageIndex * 4 + waveIndex + 1;

        public void StartWave()
        {
            if (isRunning)
                return;

            if (stages == null || stages.Length != 4)
            {
                return;
            }

            if (SpawnRequested == null)
            {
                return;
            }

            isRunning = true;
            StartCoroutine(RunAllWaves());
        }

        public void NotifyEnemyRemoved()
        {
            if (aliveEnemyCount > 0)
            {
                aliveEnemyCount--;
            }
        }

        private IEnumerator RunAllWaves()
        {
            for (stageIndex = 0; stageIndex < stages.Length; stageIndex++)
            {
                StageData stage = stages[stageIndex];
                List<JJBWaveData> waves = stage != null ? stage.waveList : null;

                if (waves == null || waves.Count != 4)
                {
                    isRunning = false;
                    yield break;
                }

                for (waveIndex = 0; waveIndex < waves.Count; waveIndex++)
                {
                    JJBWaveData wave = waves[waveIndex];

                    if (wave == null)
                    {
                        isRunning = false;
                        yield break;
                    }
                    
                    if (OnWaveStarted != null)
                    {
                        bool readyToSpawn = false;
                        OnWaveStarted.Invoke(wave, () => readyToSpawn = true);
                        yield return new WaitUntil(() => readyToSpawn);
                    }
                    
                    yield return SpawnWave(wave);
                    yield return new WaitUntil(() => aliveEnemyCount == 0);
                    OnWaveCleared?.Invoke(stageIndex + 1, waveIndex + 1);

                    bool isLastWave = stageIndex == stages.Length - 1 && waveIndex == waves.Count - 1;

                    if (!isLastWave)
                    {
                        yield return new WaitForSeconds(wave.NextWaveDelay);
                    }
                }
            }

            isRunning = false;
            WaveCompleted?.Invoke(true);
        }

        private IEnumerator SpawnWave(JJBWaveData wave)
        {
            foreach (JJBSpawnGroup group in wave.SpawnGroups)
            {
                if (group == null)
                {
                    continue;
                }
                
                yield return new WaitForSeconds(group.GroupDelay);

                for (int i = 0; i < group.SpawnCount; i++)
                {
                    aliveEnemyCount++;
                    SpawnRequested?.Invoke(group);
                    
                    if (i < group.SpawnCount - 1)
                    {
                        yield return new WaitForSeconds(group.SpawnInterval);
                    }
                }
            }
        }
    }
}