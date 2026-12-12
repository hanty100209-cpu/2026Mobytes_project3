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

        // [JCY 전투 연출] 화면의 모든 적 (주 대상이 맨 앞)
        protected override void PlayCombatFx(Unit caster, JHY_HealthModule target)
        {
            List<JHY_HealthModule> enemies = FindAllEnemies();
            enemies.Remove(target);
            enemies.Insert(0, target);
            JCY.CombatFX.JCY_CombatFxBridge.PlaySkill(caster, enemies);
        }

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
