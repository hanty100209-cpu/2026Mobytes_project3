using System.Collections.Generic;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "UnitList", menuName = "SO/UnitList", order = 0)]
    public class UnitDataListSO : ScriptableObject
    {
        public List<UnitDataSO> unitList;
    }
}