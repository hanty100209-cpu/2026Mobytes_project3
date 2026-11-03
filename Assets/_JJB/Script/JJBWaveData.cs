using System.Collections.Generic;
using UnityEngine;

namespace _JJB.Script
{
    [CreateAssetMenu(fileName = "WaveData", menuName = "JJB/WaveData")]
    public class JJBWaveData : ScriptableObject
    {
        [SerializeField] private JJBSpawnGroup[] spawnGroups = new JJBSpawnGroup[10];

        public IReadOnlyList<JJBSpawnGroup> SpawnGroups => spawnGroups;
    }
}