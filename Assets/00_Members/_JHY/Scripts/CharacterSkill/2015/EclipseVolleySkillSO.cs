using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    // 2015 루나 - 월식 집속탄: 최대 3명을 쏜다. 맞힌 적이 적을수록 주 대상에게 더 큰 피해를 준다.
    [CreateAssetMenu(fileName = "EclipseVolleySkill", menuName = "SO/Skill/2015 EclipseVolley")]
    public class EclipseVolleySkillSO : SkillDataSO
    {
        [SerializeField] private int maxTargets = 3;
        [SerializeField] private float splashRadius = 2.5f;
        [SerializeField] private float damageScale = 1f;
        [SerializeField] private float bonusPerMissing = 0.5f; // 빈 자리 1개당 주 대상 피해 +50%

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            var enemies = FindEnemies(caster, target.transform.position, splashRadius, maxTargets, target);

            // 예) 3명 중 1명만 맞으면 빈 자리 2개 → 주 대상 피해 ×2
            int missing = maxTargets - enemies.Count;
            float mainScale = damageScale * (1f + bonusPerMissing * missing);

            foreach (var enemy in enemies)
            {
                float scale = enemy == target ? mainScale : damageScale;

                caster.AttackCompo.PlayAttackEffect(enemy.transform.position);
                DealDamage(caster, enemy, GetSkillDamage(caster, scale));
            }
        }
    }
}
