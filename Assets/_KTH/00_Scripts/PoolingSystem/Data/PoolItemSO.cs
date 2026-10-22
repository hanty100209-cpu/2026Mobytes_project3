using UnityEngine;

namespace _00_Scripts.Combat.PoolingSystem.Data
{
    [CreateAssetMenu(fileName = "PoolItemSO", menuName = "SO/Pool/Item", order = 0)]
    public class PoolItemSO : ScriptableObject
    {
        [SerializeField] private GameObject prefab;
        [SerializeField, Min(0)] private int initialCount = 10;

        public GameObject Prefab => prefab;
        public int InitialCount => initialCount;
    }
}