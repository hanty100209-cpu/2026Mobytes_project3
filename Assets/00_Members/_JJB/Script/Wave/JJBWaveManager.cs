using _JJB.Script;
using _KTH._02_Scripts.CoreLib;
using _KTH._02_Scripts.Data;
using _KTH._02_Scripts.Loading;
using System;
using System.Collections;
using System.Collections.Generic;
using _00_Members._JJB.Script.Wave;
using UnityEngine;

namespace _00_Members._JJB.Script
{
    public class JJBWaveManager : MonoSingleton<JJBWaveManager>
    {
        [SerializeField, Min(1)] private int maxInfiniteWave = 1000000;
        
        private StageData _stage;
        
        public event Action<JJBSpawnGroup> SpawnRequested;
        public event Action<JJBWaveData, Action> OnWaveStarted;
        public event Action WaveBeginning;
        public event Action<int, int> OnWaveCleared;
        public event Action<int> OnStageCleared;
        public event Action<bool> WaveCompleted;
        public event Action<Action> OnBossIncoming;
        
        private static readonly int[] WaveCoins = { 20, 10, 10, 15, 15, 20, 20, 25, 30, 35 };
        private bool IsCampaign => _stage != null && _stage.stageNum >= 1 && _stage.stageNum <= 4;
        private bool running;
        private int waveIndex;

        private int aliveEnemyCount;
        
        public bool IsInfinite => _stage != null && _stage.waveList != null && _stage.waveList.Count > 0 && _stage.waveList[0] is JJBInfiniteWave;
        public int CurrentStageNumber => _stage.stageNum-1;
        public int CurrentWaveNumber => waveIndex + 1;
        
        public void Init(StageData stage, int? savedCoins = null)
        {
            _stage = stage;
            if (IsCampaign)
                ResourceManager.Instance.SetBattleCoins(savedCoins ?? WaveCoins[0]);
        }

        // 이어하기: 해당 웨이브의 선택 단계부터 시작
        public void SetWaveIndex(int index)
        {
            if (_stage == null || _stage.waveList == null || _stage.waveList.Count == 0)
                return;

            waveIndex = _stage.waveList[0] is JJBInfiniteWave ? Mathf.Max(0, index) : Mathf.Clamp(index, 0, _stage.waveList.Count - 1);
        }

        public void StartWave()
        {
            if (running || _stage == null || SpawnRequested == null)
            {
                return;
            }
            StartCoroutine(RunWave());
        }

        public void NotifyEnemyRemoved()
        {
            if (aliveEnemyCount > 0)
            {
                aliveEnemyCount--;
            }
        }

        private IEnumerator RunWave()
        {
            List<JJBWaveData> waves = _stage != null ? _stage.waveList : null;

            if (waves == null || waves.Count == 0)
            {
                yield break;
            }

            JJBWaveData wave = waves[0] is JJBInfiniteWave ? waves[0] : waves[waveIndex];

            if (wave == null)
            {
                yield break;
            }
            
            if (wave is JJBInfiniteWave infiniteWave)
            {
                List<JJBSpawnGroup> groups = infiniteWave.GenerateGroups(CurrentWaveNumber);
                if (groups.Count == 0) yield break;

                running = true;
                WaveBeginning?.Invoke();
                yield return SpawnGroups(groups);
                yield return new WaitUntil(() => aliveEnemyCount == 0);

                running = false;
                if (CurrentWaveNumber >= maxInfiniteWave)
                {
                    WaveCompleted?.Invoke(true);
                    OnStageCleared?.Invoke(CurrentStageNumber);
                }
                else
                {
                    waveIndex++;
                    WaveCompleted?.Invoke(false);
                    OnWaveCleared?.Invoke(CurrentStageNumber, CurrentWaveNumber);
                }
                yield break;
            }

            running = true;
            WaveBeginning?.Invoke();
            if (OnWaveStarted != null)
            {
                bool readyToSpawn = false;
                OnWaveStarted.Invoke(wave, () => readyToSpawn = true);
                yield return new WaitUntil(() => readyToSpawn);
            }

            yield return SpawnGroups(wave.SpawnGroups);
            yield return new WaitUntil(() => aliveEnemyCount == 0);

            if (waveIndex < waves.Count - 1)
            {
                waveIndex++;
                if (IsCampaign && waveIndex < WaveCoins.Length)
                    ResourceManager.Instance.AddBattleCoins(WaveCoins[waveIndex]);
                running = false;
                WaveCompleted?.Invoke(false);
                OnWaveCleared?.Invoke(CurrentStageNumber, CurrentWaveNumber);
            }

            else
            {
                WaveCompleted?.Invoke(true);
                OnStageCleared?.Invoke(CurrentStageNumber);
            }
        }
        
        private IEnumerator SpawnGroups(IReadOnlyList<JJBSpawnGroup> groups)
        {
            if (IsCampaign)
            {
                // Spread each type evenly over the wave, retaining its exact count.
                var order = new List<(float time, JJBSpawnGroup group)>();
                foreach (var group in groups)
                {
                    if (group == null || group.IsBoss) continue;
                    for (int i = 0; i < group.SpawnCount; i++)
                        order.Add(((i + 0.5f) / group.SpawnCount, group));
                }
                order.Sort((a, b) => a.time.CompareTo(b.time));
                foreach (var entry in order)
                {
                    aliveEnemyCount++;
                    SpawnRequested?.Invoke(entry.group);
                    yield return new WaitForSeconds(Mathf.Max(1.3f, entry.group.SpawnInterval));
                }
            }

            foreach (JJBSpawnGroup group in groups)
            {
                if (group == null || (IsCampaign && !group.IsBoss))
                {
                    continue;
                }
                
                if (group.IsBoss)
                {
                    yield return new WaitUntil(() => aliveEnemyCount == 0);
                }
                
                yield return new WaitForSeconds(group.GroupDelay);

                if (group.IsBoss && OnBossIncoming != null)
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
    }
}
