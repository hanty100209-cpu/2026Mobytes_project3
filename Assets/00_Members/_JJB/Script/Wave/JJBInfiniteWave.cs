using System.Collections.Generic;
using _JJB.Script;
using UnityEngine;

namespace _00_Members._JJB.Script.Wave
{
    [CreateAssetMenu(fileName = "InfiniteWave", menuName = "SO/Wave/InfiniteWave")]
    public class JJBInfiniteWave : JJBWaveData
    {
        [Header("Enemy Settings"), SerializeField] private List<JJBSpawnGroup> enemyCandidates = new();
        [SerializeField, Min(1)] private int startCount = 5;
        [SerializeField, Min(0)] private int commonDifference = 2;

        [Header("Stat Scaling"), SerializeField, Min(1f)] private float baseMultiplier = 1.5f;
        [SerializeField, Min(1f)] private float tenWaveMultiplier = 1.2f;
        [SerializeField, Min(1)] private int boostWaveInterval = 10;

        [Header("Boss Settings"), SerializeField] private List<JJBSpawnGroup> bossCandidates = new();
        [SerializeField, Min(1)] private int bossWaveInterval = 10;
        [SerializeField, Min(1)] private int bossAddWaveInterval = 20;

        public float GetStatMultiplier(int waveNumber)
        {
            int boostSteps = waveNumber / boostWaveInterval;
            return baseMultiplier * Mathf.Pow(tenWaveMultiplier, boostSteps);
        }

        public List<JJBSpawnGroup> GenerateGroups(int waveNumber)
        {
            List<JJBSpawnGroup> result = new();
            float multiplier = GetStatMultiplier(waveNumber);

            AddRandomEnemies(result, waveNumber, multiplier);
            AddBossesIfNeeded(result, waveNumber, multiplier);

            return result;
        }

        private void AddRandomEnemies(List<JJBSpawnGroup> result, int waveNumber, float multiplier)
        {
            if (enemyCandidates == null || enemyCandidates.Count == 0)
            {
                return;
            }

            int totalCount = startCount + (waveNumber - 1) * commonDifference;

            for (int i = 0; i < totalCount; i++)
            {
                JJBSpawnGroup template = enemyCandidates[Random.Range(0, enemyCandidates.Count)];
                if (template == null) continue;

                float delay = i == 0 ? template.GroupDelay : template.SpawnInterval;
                result.Add(new JJBSpawnGroup(
                    template.EnemyPrefab,
                    1,
                    0f,
                    delay,
                    template.PoolItemName,
                    false,
                    multiplier
                ));
            }
        }

        private void AddBossesIfNeeded(List<JJBSpawnGroup> result, int waveNumber, float multiplier)
        {
            if (bossCandidates == null || bossCandidates.Count == 0)
            {
                return;
            }

            if (waveNumber % bossWaveInterval != 0)
            {
                return;
            }

            int bossCount = 1 + (waveNumber / bossAddWaveInterval);

            for (int i = 0; i < bossCount; i++)
            {
                JJBSpawnGroup boss = bossCandidates[i % bossCandidates.Count];
                if (boss == null) continue;

                result.Add(new JJBSpawnGroup(
                    boss.EnemyPrefab,
                    1,
                    0f,
                    boss.GroupDelay,
                    boss.PoolItemName,
                    true,
                    multiplier
                ));
            }
        }
    }
}