using UnityEngine;

namespace _00_Scripts.SO
{
    [CreateAssetMenu(fileName = "TowerDataList", menuName = "SO/TowerData/List", order = 0)]
    public class TowerDataList : ScriptableObject
    {
        public TowerData[] list;
    }
}