using System.Collections.Generic;
using UnityEngine;

namespace _JJB.Script
{
    [CreateAssetMenu(fileName = "StageData", menuName = "JJB/StageData")]
    public class JJBStageData : ScriptableObject
    {
        [SerializeField] private JJBWaveData[] waves = new JJBWaveData[4];

        public IReadOnlyList<JJBWaveData> Waves => waves;
    }
}