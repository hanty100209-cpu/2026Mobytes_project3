using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "KnockbackSkill", menuName = "SO/Skill/Knockback")]
    public class KnockbackSkillSO : SkillDataSO
    {
        [SerializeField] private float knockbackDistance = 0.5f;
        [SerializeField] private float knockbackDuration = 0.15f;
        [SerializeField] private float damageScale = 1f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            Vector2 dir = target.transform.position - caster.transform.position;
            int damage = GetSkillDamage(caster, damageScale);

            DealDamage(caster, target, damage);
            EnemyStatusReceiver.Get(target).Knockback(dir, knockbackDistance, knockbackDuration);
        }
    }
}
