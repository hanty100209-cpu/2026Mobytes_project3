using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Data
{
    [CreateAssetMenu(fileName = "TowerDataList", menuName = "SO/Sample1/TowerData/List", order = 0)]
    public class TowerDataList : ScriptableObject
    {
        public TowerData[] list;
    }
}