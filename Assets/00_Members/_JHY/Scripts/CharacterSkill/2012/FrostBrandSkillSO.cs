using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "FrostBrandSkill", menuName = "SO/Skill/2012 FrostBrand")]
    public class FrostBrandSkillSO : SkillDataSO
    {
        [SerializeField] private float freezeDuration = 1f;
        [SerializeField] private float chillDuration = 3f;
        [SerializeField] private float tickInterval = 0.5f;
        [SerializeField] private float tickDamageScale = 0.15f;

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
            int chillDamage = GetSkillDamage(caster, tickDamageScale);
            List<JHY_HealthModule> enemies = FindAllEnemies();

            foreach (JHY_HealthModule enemy in enemies)
            {
                EnemyStatusReceiver status = EnemyStatusReceiver.Get(enemy);

                status.Freeze(freezeDuration);
                status.Dot(caster.gameObject, chillDamage, tickInterval, chillDuration);

                PlaySkillEffect(enemy.transform.position, Vector2.right);
            }
        }
    }
}
