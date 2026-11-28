using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    // 2011 솔라 - 여명의 반격: 모든 적을 밀쳐내고 잠시 발을 묶는다.
    [CreateAssetMenu(fileName = "DawnCounterSkill", menuName = "SO/Skill/2011 DawnCounter")]
    public class DawnCounterSkillSO : SkillDataSO
    {
        [SerializeField] private float knockbackDistance = 0.6f;
        [SerializeField] private float knockbackDuration = 0.18f;
        [SerializeField] private float rootDuration = 1f;
        [SerializeField] private float damageScale = 0.5f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            foreach (var enemy in FindAllEnemies())
            {
                DealDamage(caster, enemy, GetSkillDamage(caster, damageScale));

                Vector2 dir = enemy.transform.position - caster.transform.position;
                var status = EnemyStatusReceiver.Get(enemy);
                status.Knockback(dir, knockbackDistance, knockbackDuration);
                status.Root(knockbackDuration + rootDuration);
            }
        }
    }
}
