using System.Collections.Generic;
using UnityEngine;

namespace _00_Scripts.Combat.PoolingSystem.Data
{
    [CreateAssetMenu(fileName = "PoolingList", menuName = "SO/Pool/List", order = 0)]
    public class PoolingListSO : ScriptableObject
    {
        public List<PoolItemSO> list;  
    }
}