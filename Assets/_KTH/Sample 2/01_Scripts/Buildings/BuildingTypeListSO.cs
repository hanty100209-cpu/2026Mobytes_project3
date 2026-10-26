using System.Collections.Generic;
using UnityEngine;

namespace _KTH.Sample_2._01_Scripts.Buildings
{
    [CreateAssetMenu(fileName = "BuildingTypeListSO", menuName = "SO/Sample2/BuildingTypeListSO")]
    public class BuildingTypeListSO : ScriptableObject
    {
        public List<BuildingTypeSO> list;
    }
}