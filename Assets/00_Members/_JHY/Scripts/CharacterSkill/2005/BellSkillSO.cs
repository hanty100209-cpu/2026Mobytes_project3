using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "BellSkill", menuName = "SO/Skill/2005 Bell")]
    public class BellSkillSO : SkillDataSO
    {
        [SerializeField] private float searchRadius = 6f;
        [SerializeField] private int reduceCount = 1;

        // [JCY 전투 연출] Execute 가 고를 아군 한 명 (남은 평타가 있는 가장 가까운 딜러)
        protected override void PlayCombatFx(Unit caster, JHY_HealthModule target)
        {
            foreach (UnitAttackBase ally in FindAllyDealers(caster, searchRadius))
            {
                if (ally.RemainingAttacksToSkill <= 0) continue;
                JCY.CombatFX.JCY_CombatFxBridge.PlaySupportSkill(caster, new[] { ally });
                return;
            }
        }

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            List<UnitAttackBase> allies = FindAllyDealers(caster, searchRadius);

            foreach (UnitAttackBase ally in allies)
            {
                if (ally.RemainingAttacksToSkill <= 0) continue;

                ally.ReduceRemainingAttacks(reduceCount);

                Vector3 effectPos = ally.transform.position;
                if (ally.Owner != null)
                    effectPos = ally.Owner.CenterPosition;

                PlaySkillEffect(effectPos, Vector2.right);
                return;
            }
        }
    }
}
