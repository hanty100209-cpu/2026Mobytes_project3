using System.Collections.Generic;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Pool
{
    [CreateAssetMenu(fileName = "PoolingList", menuName = "SO/Pool/List", order = 0)]
    public class PoolingListSO : ScriptableObject
    {
        public List<PoolItemSO> list;
    }
}