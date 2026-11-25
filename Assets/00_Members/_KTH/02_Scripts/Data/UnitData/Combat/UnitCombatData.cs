using System;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [Serializable]
    public sealed class UnitCombatData
    {
        [SerializeField] private UnitLevelStats[] statsByLevel;

        [field: SerializeField] public SkillDataSO Skill { get; private set; }

        public UnitLevelStats GetStats(int level)
        {
            if (statsByLevel == null || statsByLevel.Length == 0)
                return default;

            return statsByLevel[Mathf.Clamp(level, 0, statsByLevel.Length - 1)];
        }
    }
}
