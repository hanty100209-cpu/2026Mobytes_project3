using _00_Scripts.Combat.PoolingSystem.Data;
using UnityEngine;

namespace _00_Scripts.SO
{
    [CreateAssetMenu(fileName = "EnemyData", menuName = "SO/Enemy/EnemyData", order = 0)]
    public class EnemyData : ScriptableObject
    {
        public int health;
        public float duration;
        public PoolItemSO poolItem;
    }
}