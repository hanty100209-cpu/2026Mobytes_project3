using _KTH.Sample_1._02.Scripts.Modules.Pool;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Data
{
    [CreateAssetMenu(fileName = "EnemyData", menuName = "SO/Sample1/Enemy/EnemyData", order = 0)]
    public class EnemyData : ScriptableObject
    {
        public int health;
        public float duration;
        public int gold;
        public PoolItemSO poolItem;
    }
}