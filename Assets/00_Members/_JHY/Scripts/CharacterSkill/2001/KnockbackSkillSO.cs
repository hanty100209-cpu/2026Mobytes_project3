using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    // 2001 로웬 - 방패 밀치기: 가장 가까운 적 1명을 밀쳐낸다.
    [CreateAssetMenu(fileName = "KnockbackSkill", menuName = "SO/Skill/Knockback")]
    public class KnockbackSkillSO : SkillDataSO
    {
        [SerializeField] private float knockbackDistance = 0.5f;
        [SerializeField] private float knockbackDuration = 0.15f;
        [SerializeField] private float damageScale = 1f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            // 유닛 → 적 방향으로 민다
            Vector2 dir = target.transform.position - caster.transform.position;

            DealDamage(caster, target, GetSkillDamage(caster, damageScale));
            EnemyStatusReceiver.Get(target).Knockback(dir, knockbackDistance, knockbackDuration);
        }
    }
}
