using System;
using _KTH.Sample_1._02.Scripts.Game.Combat.Towers;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Data
{
    [CreateAssetMenu(fileName = "Tower_", menuName = "SO/Sample1/Tower/TowerData", order = 0)]
    public class TowerData : ScriptableObject
    {
        public string towerId;
        public Sprite towerIcon;
        public int towerPrice;
        public Tower towerPrefab;
        public TowerLevelData[] levelDataList;

        private void OnValidate()
        {
            for (int i = 0; i < levelDataList.Length; i++)
                levelDataList[i].level = i + 1;
        }
    }

    [Serializable]
    public struct TowerLevelData
    {
        public Sprite towerIcon;
        public float detectRange;
        public int damage;
        public float rate;
        public int level;
        public int upgradeCost;
        public int sellPrice;
    }
}