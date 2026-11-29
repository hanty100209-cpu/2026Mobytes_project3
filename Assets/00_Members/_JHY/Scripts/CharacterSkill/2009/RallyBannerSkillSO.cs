using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "RallyBannerSkill", menuName = "SO/Skill/2009 RallyBanner")]
    public class RallyBannerSkillSO : SkillDataSO
    {
        [SerializeField] private float radius = 4f;
        [SerializeField] private float attackSpeedMultiplier = 1.3f;
        [SerializeField] private float duration = 4f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            foreach (var ally in FindAllyDealers(caster, radius))
            {
                ally.ApplyAttackSpeedBuff(attackSpeedMultiplier, duration);
            }
        }
    }
}
