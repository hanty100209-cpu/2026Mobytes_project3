using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "DawnCounterSkill", menuName = "SO/Skill/2011 DawnCounter")]
    public class DawnCounterSkillSO : SkillDataSO
    {
        [SerializeField] private float knockbackDistance = 0.6f;
        [SerializeField] private float knockbackDuration = 0.18f;
        [SerializeField] private float rootDuration = 1f;
        [SerializeField] private float damageScale = 0.5f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            List<JHY_HealthModule> enemies = FindAllEnemies();

            foreach (JHY_HealthModule enemy in enemies)
            {
                int damage = GetSkillDamage(caster, damageScale);
                DealDamage(caster, enemy, damage);

                Vector2 dir = enemy.transform.position - caster.transform.position;
                EnemyStatusReceiver status = EnemyStatusReceiver.Get(enemy);

                status.Knockback(dir, knockbackDistance, knockbackDuration);
                status.Root(knockbackDuration + rootDuration);
            }
        }
    }
}
