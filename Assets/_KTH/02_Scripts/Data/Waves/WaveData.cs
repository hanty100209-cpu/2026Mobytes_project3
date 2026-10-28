using System;
using UnityEngine;

namespace _KTH._02_Scripts.Data.Waves
{
    [CreateAssetMenu(fileName = "WaveData", menuName = "SO/Sample1/Wave/WaveData", order = 0)]
    public class WaveData : ScriptableObject
    {
        public SpawnGroup[] spawnGroups;
    }

    [Serializable]
    public class SpawnGroup
    {
        public EnemyData enemyData;
        public int count;
        public float spawnInterval;
        public float delayBeforeGroup;
    }
}