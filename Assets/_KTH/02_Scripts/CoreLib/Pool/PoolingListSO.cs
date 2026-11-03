using System.Collections.Generic;
using UnityEngine;

namespace _KTH._02_Scripts.CoreLib.Pool
{
    [CreateAssetMenu(fileName = "PoolingList", menuName = "SO/Pool/List", order = 0)]
    public class PoolingListSO : ScriptableObject
    {
        public List<PoolItemSO> list;
    }
}