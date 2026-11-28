using System;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [Serializable]
    public sealed class UnitCombatData
    {
        [SerializeField] private UnitLevelStats[] statsByLevel;
        [SerializeField] private string skillName;
        [SerializeField, TextArea] private string skillDescription;

        public string SkillName => !string.IsNullOrWhiteSpace(skillName)
            ? skillName
            : Skill == null ? null
            : string.IsNullOrWhiteSpace(Skill.DisplayName) ? Skill.name : Skill.DisplayName;

        public string SkillDescription => !string.IsNullOrWhiteSpace(skillDescription)
            ? skillDescription : Skill?.Description;

        [field: SerializeField] public SkillDataSO Skill { get; private set; }

        public UnitLevelStats GetStats(int level)
        {
            if (statsByLevel == null || statsByLevel.Length == 0)
                return default;

            return statsByLevel[Mathf.Clamp(level, 0, statsByLevel.Length - 1)];
        }
    }
}
