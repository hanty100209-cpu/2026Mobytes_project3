using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "StarRevelationSkill", menuName = "SO/Skill/2016 StarRevelation")]
    public class StarRevelationSkillSO : SkillDataSO
    {
        [SerializeField] private float radius = 4f;
        [SerializeField] private float attackSpeedMultiplier = 1.25f;
        [SerializeField] private float buffDuration = 4f;
        [SerializeField] private float skillDamageBonus = 0.25f;
        [SerializeField] private int reduceCount = 1;

        // [JCY 전투 연출] Execute 와 같은 아군
        protected override void PlayCombatFx(Unit caster, JHY_HealthModule target)
        {
            JCY.CombatFX.JCY_CombatFxBridge.PlaySupportSkill(caster, FindAllyDealers(caster, radius));
        }

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            List<UnitAttackBase> allies = FindAllyDealers(caster, radius);

            foreach (UnitAttackBase ally in allies)
            {
                ally.ApplyAttackSpeedBuff(attackSpeedMultiplier, buffDuration);
                ally.AddNextSkillDamageBonus(skillDamageBonus);
                ally.ReduceRemainingAttacks(reduceCount);
                PlaySkillEffect(ally.transform.position, Vector2.right, 0.55f);
            }
        }
    }
}
