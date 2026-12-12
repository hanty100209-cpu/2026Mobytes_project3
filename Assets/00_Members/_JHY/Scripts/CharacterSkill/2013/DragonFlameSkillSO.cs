using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "DragonFlameSkill", menuName = "SO/Skill/2013 DragonFlame")]
    public class DragonFlameSkillSO : SkillDataSO
    {
        [SerializeField] private int maxTargets = 3;
        [SerializeField] private float radius = 1.8f;
        [SerializeField] private float damageScale = 1.2f;
        [SerializeField] private float burnDuration = 2f;
        [SerializeField] private float tickInterval = 0.5f;
        [SerializeField] private float tickDamageScale = 0.2f;

        // [JCY 전투 연출] Execute 와 같은 대상
        protected override void PlayCombatFx(Unit caster, JHY_HealthModule target)
        {
            JCY.CombatFX.JCY_CombatFxBridge.PlaySkill(caster, FindEnemies(caster, target.transform.position, radius, maxTargets, target));
        }

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            int burnDamage = GetSkillDamage(caster, tickDamageScale);
            List<JHY_HealthModule> enemies = FindEnemies(caster, target.transform.position, radius, maxTargets, target);

            foreach (JHY_HealthModule enemy in enemies)
            {
                PlaySkillEffect(enemy.transform.position, Vector2.right, 0.75f, impactOnly: true);
                int damage = GetSkillDamage(caster, damageScale);
                DealDamage(caster, enemy, damage);

                EnemyStatusReceiver.Get(enemy).Dot(caster.gameObject, burnDamage, tickInterval, burnDuration);
            }
        }
    }
}
