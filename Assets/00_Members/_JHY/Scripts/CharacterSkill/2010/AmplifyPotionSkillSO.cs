using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    // 2010 브라이어 - 증폭 물약: 주변 아군 딜러의 다음 공격 스킬 피해를 높인다.
    [CreateAssetMenu(fileName = "AmplifyPotionSkill", menuName = "SO/Skill/2010 AmplifyPotion")]
    public class AmplifyPotionSkillSO : SkillDataSO
    {
        [SerializeField] private float radius = 4f;
        [SerializeField] private float skillDamageBonus = 0.3f; // 0.3 = +30%

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            foreach (var ally in FindAllyDealers(caster, radius))
            {
                ally.AddNextSkillDamageBonus(skillDamageBonus);
            }
        }
    }
}
