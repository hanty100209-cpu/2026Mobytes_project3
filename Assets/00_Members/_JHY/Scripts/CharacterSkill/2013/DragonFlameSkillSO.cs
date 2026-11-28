using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    // 2013 이그니스 - 용염 가르기: 최대 3명을 베어 2초간 화상을 입힌다.
    [CreateAssetMenu(fileName = "DragonFlameSkill", menuName = "SO/Skill/2013 DragonFlame")]
    public class DragonFlameSkillSO : SkillDataSO
    {
        [SerializeField] private int maxTargets = 3;
        [SerializeField] private float radius = 1.8f;
        [SerializeField] private float damageScale = 1.2f;
        [SerializeField] private float burnDuration = 2f;
        [SerializeField] private float tickInterval = 0.5f;
        [SerializeField] private float tickDamageScale = 0.2f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            int burnDamage = GetSkillDamage(caster, tickDamageScale);

            var enemies = FindEnemies(caster, target.transform.position, radius, maxTargets, target);
            foreach (var enemy in enemies)
            {
                DealDamage(caster, enemy, GetSkillDamage(caster, damageScale));
                EnemyStatusReceiver.Get(enemy).Dot(caster.gameObject, burnDamage, tickInterval, burnDuration);
            }
        }
    }
}
