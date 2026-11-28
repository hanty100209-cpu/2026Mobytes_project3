using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    // 2007 더스크 - 독니 찌르기: 적 1명을 찔러 3초간 중독시킨다.
    [CreateAssetMenu(fileName = "PoisonStabSkill", menuName = "SO/Skill/2007 PoisonStab")]
    public class PoisonStabSkillSO : SkillDataSO
    {
        [SerializeField] private float damageScale = 1.2f;
        [SerializeField] private float poisonDuration = 3f;
        [SerializeField] private float tickInterval = 0.5f;
        [SerializeField] private float tickDamageScale = 0.2f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            DealDamage(caster, target, GetSkillDamage(caster, damageScale));

            int poisonDamage = GetSkillDamage(caster, tickDamageScale);
            EnemyStatusReceiver.Get(target).Dot(caster.gameObject, poisonDamage, tickInterval, poisonDuration);
        }
    }
}
