using System;
using System.Collections.Generic;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "UnitEnhancementData", menuName = "SO/Unit Enhancement")]
    public sealed class UnitEnhancementDataSO : ScriptableObject
    {
        [Serializable]
        public struct Stage
        {
            [Min(1)] public int number;
            public int requiredDuplicates;
            [TextArea] public string effectDescription;
        }

        [SerializeField] private Stage[] stages = Array.Empty<Stage>();

        public IReadOnlyList<Stage> Stages => stages;
    }
}
