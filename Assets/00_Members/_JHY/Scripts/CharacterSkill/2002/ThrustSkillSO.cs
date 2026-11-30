using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "ThrustSkill", menuName = "SO/Skill/2002 Thrust")]
    public class ThrustSkillSO : SkillDataSO
    {
        [SerializeField] private float damageScale = 1.8f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            int damage = GetSkillDamage(caster, damageScale);
            DealDamage(caster, target, damage);
        }
    }
}
