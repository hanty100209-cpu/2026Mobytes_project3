using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "EclipseVolleySkill", menuName = "SO/Skill/2015 EclipseVolley")]
    public class EclipseVolleySkillSO : SkillDataSO
    {
        [SerializeField] private int maxTargets = 3;
        [SerializeField] private float splashRadius = 2.5f;
        [SerializeField] private float damageScale = 1f;
        [SerializeField] private float bonusPerMissing = 0.5f; 

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            var enemies = FindEnemies(caster, target.transform.position, splashRadius, maxTargets, target);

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
