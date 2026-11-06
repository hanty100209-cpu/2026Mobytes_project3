using System.Collections.Generic;
using _KTH._02_Scripts.Data.Waves;
using UnityEngine;

namespace _KTH._02_Scripts.Loading
{
    [CreateAssetMenu(fileName = "StageData", menuName = "SO/Stage/Data")]
    public class StageData : ScriptableObject
    {
        public TileMap_HTY stage;
        public List<WaveData> waveList = new();
        public List<UnitDataSO> unitDataList = new();
    }
}
