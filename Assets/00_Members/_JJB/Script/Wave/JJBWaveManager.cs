using _JJB.Script;
using _KTH._02_Scripts.CoreLib;
using _KTH._02_Scripts.Data;
using _KTH._02_Scripts.Loading;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace _00_Members._JJB.Script
{
    public class JJBWaveManager : MonoSingleton<JJBWaveManager>
    {
        private StageData _stage;
        public event Action<Action> OnCharacterSelectRequested;
        public event Action<JJBSpawnGroup> SpawnRequested;
        public event Action<JJBWaveData, Action> OnWaveStarted;
        public event Action WaveBeginning;
        public event Action<int, int> OnWaveCleared;
        public event Action<int> OnStageCleared;
        public event Action<bool> WaveCompleted;
        public event Action<Action> OnBossIncoming;
        
        private int waveIndex;

        private int aliveEnemyCount;
        private bool isRunning;

        public int CurrentStageNumber => _stage.stageNum-1;
        public int CurrentWaveNumber => waveIndex + 1;

        public void Init(StageData stage)
        {
            _stage = stage;
        }
        
        public void StartWave()
        {
            if (isRunning)
                return;

            if (_stage == null)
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
            List<JJBWaveData> waves = _stage != null ? _stage.waveList : null;

            if (waves == null || waves.Count == 0)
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

                WaveBeginning?.Invoke();
                if (OnWaveStarted != null)
                {
                    bool readyToSpawn = false;
                    OnWaveStarted.Invoke(wave, () => readyToSpawn = true);
                    yield return new WaitUntil(() => readyToSpawn);
                }

                yield return SpawnWave(wave);
                yield return new WaitUntil(() => aliveEnemyCount == 0);
                OnWaveCleared?.Invoke(CurrentStageNumber, CurrentWaveNumber);
                
                Debug.Log($"[Select1] waveIndex={waveIndex}, count={waves.Count}, 구독자={OnCharacterSelectRequested?.GetInvocationList().Length ?? 0}");

                if (waveIndex < waves.Count - 1)
                {
                    if (OnCharacterSelectRequested != null)
                    {
                        bool selectionDone = false;
                        OnCharacterSelectRequested.Invoke(() => selectionDone = true);
                        yield return new WaitUntil(() => selectionDone);
                    }

                    yield return new WaitForSeconds(wave.NextWaveDelay);
                }
            }

            isRunning = false;
            OnStageCleared?.Invoke(CurrentStageNumber);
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

                if (IsBossGroup(group) && OnBossIncoming != null)
                {
                    bool ready = false;
                    OnBossIncoming.Invoke(() => ready = true);
                    yield return new WaitUntil(() => ready);
                }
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
        private bool IsBossGroup(JJBSpawnGroup group)
        {
            return group.EnemyPrefab != null&& group.EnemyPrefab.TryGetComponent(out EnemyFSM fsm) && fsm.Data != null && fsm.Data.Type == EnemyType.Boss;
        }
    }
}
