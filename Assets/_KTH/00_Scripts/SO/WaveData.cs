using UnityEngine;

namespace _00_Scripts.SO
{
    [CreateAssetMenu(fileName = "WaveData", menuName = "SO/Wave/WaveData", order = 0)]
    public class WaveData : ScriptableObject
    {
        public SpawnGroup[] spawnGroups;
    }

    [System.Serializable]
    public class SpawnGroup
    {
        public EnemyData enemyData;
        public int count;
        public float spawnInterval;
        public float delayBeforeGroup;
    }
}