using System.Collections.Generic;
using UnityEngine;

namespace _JJB.Script
{
    [CreateAssetMenu(fileName = "WaveData", menuName = "JJB/WaveData")]
    public class WaveData : ScriptableObject
    {
        [SerializeField] private SpawnGroup[] spawnGroups = new SpawnGroup[10];

        public IReadOnlyList<SpawnGroup> SpawnGroups => spawnGroups;
    }
}