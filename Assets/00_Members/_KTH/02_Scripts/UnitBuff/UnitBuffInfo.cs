using System.Collections.Generic;

namespace _KTH._02_Scripts.UnitBuff
{
    public enum ByproductBuff
    {
        AttackDamage,
        AttackRange,
        SkillDamage,
        AttackSpeed
    }
    public readonly struct UnitBuffInfo
    {
        public readonly string UnitName;
        public readonly int Stage;
        public readonly int Progress;
        public readonly int Required;
        public readonly IReadOnlyList<ByproductBuff> Effects;

        public UnitBuffInfo(string unitName, int stage, int progress, int required, IReadOnlyList<ByproductBuff> effects)
        {
            UnitName = unitName;
            Stage = stage;
            Progress = progress;
            Required = required;
            Effects = effects;
        }
    }
}