using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Units.UnitComponent;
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
            List<UnitAttackBase> allies = FindAllyDealers(caster, radius);

            foreach (UnitAttackBase ally in allies)
            {
                ally.ApplyAttackSpeedBuff(attackSpeedMultiplier, duration);
                PlaySkillEffect(ally.transform.position, Vector2.right, 0.55f);
            }
        }
    }
}
