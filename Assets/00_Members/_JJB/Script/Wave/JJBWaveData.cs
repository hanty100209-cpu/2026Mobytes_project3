using System.Collections.Generic;
using _00_Members._JJB.Script.Wave;
using UnityEngine;

namespace _JJB.Script
{
    [CreateAssetMenu(fileName = "WaveData", menuName = "JJB/WaveData")]
    public class JJBWaveData : ScriptableObject
    {
        [Header("Wave Settings")]
        [SerializeField, Min(0f)] private float nextWaveDelay = 5f;

        [Header("Spawn Groups")]
        [SerializeField] private JJBSpawnGroup[] spawnGroups = new JJBSpawnGroup[1];

        public float NextWaveDelay => nextWaveDelay;
        public IReadOnlyList<JJBSpawnGroup> SpawnGroups => spawnGroups;
    }
}