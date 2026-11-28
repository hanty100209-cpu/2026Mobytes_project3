using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    // 2008 코발트 - 서리꽃 결정: 최대 3명을 공격하고 주 대상을 얼린다.
    [CreateAssetMenu(fileName = "FrostCrystalSkill", menuName = "SO/Skill/2008 FrostCrystal")]
    public class FrostCrystalSkillSO : SkillDataSO
    {
        [SerializeField] private int maxTargets = 3;
        [SerializeField] private float splashRadius = 2f;
        [SerializeField] private float damageScale = 1f;
        [SerializeField] private float freezeDuration = 1.5f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            var enemies = FindEnemies(caster, target.transform.position, splashRadius, maxTargets, target);
            foreach (var enemy in enemies)
            {
                caster.AttackCompo.PlayAttackEffect(enemy.transform.position);
                DealDamage(caster, enemy, GetSkillDamage(caster, damageScale));
            }

            EnemyStatusReceiver.Get(target).Freeze(freezeDuration);
        }
    }
}
