using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    // 2016 아스트라 - 별의 계시: 주변 아군 딜러의 평타와 다음 공격 스킬 피해를 높이고 스킬 발동을 앞당긴다.
    [CreateAssetMenu(fileName = "StarRevelationSkill", menuName = "SO/Skill/2016 StarRevelation")]
    public class StarRevelationSkillSO : SkillDataSO
    {
        [SerializeField] private float radius = 4f;
        [SerializeField] private float attackSpeedMultiplier = 1.25f;
        [SerializeField] private float buffDuration = 4f;
        [SerializeField] private float skillDamageBonus = 0.25f;
        [SerializeField] private int reduceCount = 1;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            foreach (var ally in FindAllyDealers(caster, radius))
            {
                ally.ApplyAttackSpeedBuff(attackSpeedMultiplier, buffDuration);
                ally.AddNextSkillDamageBonus(skillDamageBonus);
                ally.ReduceRemainingAttacks(reduceCount);
            }
        }
    }
}
