using UnityEngine;

namespace _00_Scripts.SO
{
    [CreateAssetMenu(fileName = "Tower_", menuName = "SO/Tower/TowerData", order = 0)]
    public class TowerData : ScriptableObject
    {
        public string towerId;
        public Sprite towerIcon;
        public int towerPrice;
        public Tower towerPrefab;
        public TowerLevelData[] levelDataList;
    }

    [System.Serializable]
    public struct TowerLevelData
    {
        public Sprite towerIcon;
        public float detectRange;
        public int damage;
        public float rate;
        public int upgradeCost;
        public int sellPrice;
    }
}