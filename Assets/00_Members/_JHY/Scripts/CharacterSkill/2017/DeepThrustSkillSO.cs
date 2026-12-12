using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "DeepThrustSkill", menuName = "SO/Skill/2017 DeepThrust")]
    public class DeepThrustSkillSO : SkillDataSO
    {
        [SerializeField] private float damageScale = 2.5f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            int damage = GetSkillDamage(caster, damageScale);
            DealDamage(caster, target, damage);
        }
    }
}
