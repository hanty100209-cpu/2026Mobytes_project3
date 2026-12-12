using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Data;
using _JJB.Script;
using _KTH._02_Scripts.Shop;
using UnityEngine;

namespace _KTH._02_Scripts.Loading
{
    [CreateAssetMenu(fileName = "StageData", menuName = "SO/Stage/Data")]
    public class StageData : ScriptableObject
    {
        public int stageNum;
        public UnitDataSO wall;
        public Sprite previewSprite;
        public GameObject[] stage;
        public GameObject notSpawnTile;
        public GameObject navBoundyPrefab;
        public MapSkillSO_HTY[] mapSkill;
        public List<JJBWaveData> waveList = new();
        public UnitDataListSO unitDataList;
        public ShopItemListSO ShopItemList => DatabaseManager.Instance.ShopItemList;
    }
}
