using System.Collections.Generic;
using _JJB.Script;
using UnityEngine;

namespace _00_Members._JJB.Script.Wave
{
    [CreateAssetMenu(fileName = "InfiniteWave", menuName = "SO/Wave/InfiniteWave")]
    public class JJBInfiniteWave : JJBWaveData
    {
        [SerializeField, Min(1)] private int groupsPerWave = 1;
        [SerializeField, Min(1)] private int startCount = 1;
        [SerializeField, Min(0)] private int commonDifference = 2;

        public List<JJBSpawnGroup> GenerateGroups(int waveNumber)
        {
            var groups = new List<JJBSpawnGroup>();
            IReadOnlyList<JJBSpawnGroup> pool = SpawnGroups;
            if (pool == null || pool.Count == 0) 
                return groups;

            int count = startCount + Mathf.Max(0, waveNumber - 1) * commonDifference;

            for (int i = 0; i < groupsPerWave; i++)
            {
                JJBSpawnGroup template = pool[Random.Range(0, pool.Count)];
                if (template == null) continue;

                groups.Add(new JJBSpawnGroup(
                    template.EnemyPrefab,
                    template.PoolItemName,
                    count,
                    template.SpawnInterval,
                    template.GroupDelay));
            }

            return groups;
        }
    }
}