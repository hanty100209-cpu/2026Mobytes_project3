using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "AmplifyPotionSkill", menuName = "SO/Skill/2010 AmplifyPotion")]
    public class AmplifyPotionSkillSO : SkillDataSO
    {
        [SerializeField] private float radius = 4f;
        [SerializeField] private float skillDamageBonus = 0.3f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            List<UnitAttackBase> allies = FindAllyDealers(caster, radius);

            foreach (UnitAttackBase ally in allies)
            {
                ally.AddNextSkillDamageBonus(skillDamageBonus);
                PlaySkillEffect(ally.transform.position, Vector2.right, 0.55f);
            }
        }
    }
}
