using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "EclipseVolleySkill", menuName = "SO/Skill/2015 EclipseVolley")]
    public class EclipseVolleySkillSO : SkillDataSO
    {
        [SerializeField] private int maxTargets = 3;
        [SerializeField] private float splashRadius = 2.5f;
        [SerializeField] private float damageScale = 1f;
        [SerializeField] private float bonusPerMissing = 0.5f;

        protected override bool TryPlayProjectile(Unit caster, JHY_HealthModule target)
        {
            var enemies = FindEnemies(caster, target.transform.position, splashRadius, maxTargets, target);
            float mainScale = damageScale * (1f + bonusPerMissing * (maxTargets - enemies.Count));
            return JCY.CombatFX.JCY_CombatFxBridge.PlaySkill(caster, enemies,
                enemy => GetSkillDamage(caster, enemy == target ? mainScale : damageScale));
        }

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            List<JHY_HealthModule> enemies = FindEnemies(caster, target.transform.position, splashRadius, maxTargets, target);

            int missing = maxTargets - enemies.Count;
            float mainScale = damageScale * (1f + bonusPerMissing * missing);

            foreach (JHY_HealthModule enemy in enemies)
            {
                float scale = damageScale;
                if (enemy == target)
                    scale = mainScale;

                caster.AttackCompo.PlayAttackEffect(enemy.transform.position);

                int damage = GetSkillDamage(caster, scale);
                DealDamage(caster, enemy, damage);
            }
        }
    }
}
