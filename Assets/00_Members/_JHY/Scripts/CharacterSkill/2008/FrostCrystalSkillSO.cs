using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "FrostCrystalSkill", menuName = "SO/Skill/2008 FrostCrystal")]
    public class FrostCrystalSkillSO : SkillDataSO
    {
        [SerializeField] private int maxTargets = 3;
        [SerializeField] private float splashRadius = 2f;
        [SerializeField] private float damageScale = 1f;
        [SerializeField] private float freezeDuration = 1.5f;

        protected override bool TryPlayProjectile(Unit caster, JHY_HealthModule target)
        {
            var enemies = FindEnemies(caster, target.transform.position, splashRadius, maxTargets, target);
            int damage = GetSkillDamage(caster, damageScale);
            return JCY.CombatFX.JCY_CombatFxBridge.PlaySkill(caster, enemies, _ => damage, enemy =>
            {
                if (enemy == target) EnemyStatusReceiver.Get(enemy).Freeze(freezeDuration);
            });
        }

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            List<JHY_HealthModule> enemies = FindEnemies(caster, target.transform.position, splashRadius, maxTargets, target);

            foreach (JHY_HealthModule enemy in enemies)
            {
                caster.AttackCompo.PlayAttackEffect(enemy.transform.position);

                int damage = GetSkillDamage(caster, damageScale);
                DealDamage(caster, enemy, damage);
            }

            EnemyStatusReceiver.Get(target).Freeze(freezeDuration);
        }
    }
}
