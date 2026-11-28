using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    // 2006 제이드 - 비취 결계: 가까운 적 최대 3명의 발을 묶는다.
    [CreateAssetMenu(fileName = "JadeBarrierSkill", menuName = "SO/Skill/2006 JadeBarrier")]
    public class JadeBarrierSkillSO : SkillDataSO
    {
        [SerializeField] private int maxTargets = 3;
        [SerializeField] private float radius = 2.5f;
        [SerializeField] private float rootDuration = 2f;
        [SerializeField] private float damageScale = 0.5f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            var enemies = FindEnemies(caster, caster.transform.position, radius, maxTargets, target);
            foreach (var enemy in enemies)
            {
                DealDamage(caster, enemy, GetSkillDamage(caster, damageScale));
                EnemyStatusReceiver.Get(enemy).Root(rootDuration);
            }
        }
    }
}
