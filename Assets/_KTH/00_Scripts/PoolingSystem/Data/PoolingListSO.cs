using System.Collections.Generic;
using UnityEngine;

namespace _00_Scripts.Combat.PoolingSystem.Data
{
    [CreateAssetMenu(fileName = "PoolingList", menuName = "SO/Pool/List", order = 0)]
    public class PoolingListSO : ScriptableObject
    {
        [SerializeField] private List<PoolItemSO> items = new();
        
        public IReadOnlyList<PoolItemSO> Items => items;
    }
}