using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Data;
using _KTH._02_Scripts.Data.Waves;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace _KTH._02_Scripts.Loading
{
    [CreateAssetMenu(fileName = "StageData", menuName = "SO/Stage/Data")]
    public class StageData : ScriptableObject
    {
        public string stageName;
        public Sprite previewSprite;
        public Tilemap stage;
        public List<WaveData> waveList = new();
        public UnitDataListSO unitDataList;
    }
}
