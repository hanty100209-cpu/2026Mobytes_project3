using System;

namespace _00_Members._KTH._02_Scripts.Data
{
    [Serializable]
    public struct UnitLevelStats
    {
        public int damage;
        public int skillDamage;
        public float range;
        public float cooldown;
        public int attackPattern;
        [UnityEngine.TextArea] public string skillEffectDescription;
    }
}
