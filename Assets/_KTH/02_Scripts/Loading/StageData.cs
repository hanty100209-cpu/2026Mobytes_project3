using System.Collections.Generic;
using _KTH._02_Scripts.Data.Waves;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace _KTH._02_Scripts.Loading
{
    [CreateAssetMenu(fileName = "StageData", menuName = "SO/Stage/Data")]
    public class StageData : ScriptableObject
    {
        public Tilemap stage;
        public List<WaveData> waveList = new();
        public List<TowerSO_HTY> unitDataList = new();
    }
}
