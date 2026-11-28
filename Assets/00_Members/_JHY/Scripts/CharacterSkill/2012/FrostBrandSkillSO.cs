using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    // 2012 글라시온 - 혹한의 낙인: 모든 적을 잠시 얼리고 3초간 냉기 피해를 준다.
    [CreateAssetMenu(fileName = "FrostBrandSkill", menuName = "SO/Skill/2012 FrostBrand")]
    public class FrostBrandSkillSO : SkillDataSO
    {
        [SerializeField] private float freezeDuration = 1f;
        [SerializeField] private float chillDuration = 3f;
        [SerializeField] private float tickInterval = 0.5f;
        [SerializeField] private float tickDamageScale = 0.15f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            int chillDamage = GetSkillDamage(caster, tickDamageScale);

            foreach (var enemy in FindAllEnemies())
            {
                var status = EnemyStatusReceiver.Get(enemy);
                status.Freeze(freezeDuration);
                status.Dot(caster.gameObject, chillDamage, tickInterval, chillDuration);

                PlaySkillEffect(enemy.transform.position, Vector2.right);
            }
        }
    }
}
