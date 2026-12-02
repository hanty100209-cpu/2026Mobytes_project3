using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Data;
using _JJB.Script;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace _KTH._02_Scripts.Loading
{
    [CreateAssetMenu(fileName = "StageData", menuName = "SO/Stage/Data")]
    public class StageData : ScriptableObject
    {
        public string stageName;
        public Sprite previewSprite;
        public Tilemap[] stage;
        public List<JJBWaveData> waveList = new();
        public UnitDataListSO unitDataList;
    }
}
