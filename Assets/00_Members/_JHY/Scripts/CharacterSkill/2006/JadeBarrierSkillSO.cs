using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "JadeBarrierSkill", menuName = "SO/Skill/2006 JadeBarrier")]
    public class JadeBarrierSkillSO : SkillDataSO
    {
        [SerializeField] private int maxTargets = 3;
        [SerializeField] private float radius = 2.5f;
        [SerializeField] private float rootDuration = 2f;
        [SerializeField] private float damageScale = 0.5f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            List<JHY_HealthModule> enemies = FindEnemies(caster, caster.transform.position, radius, maxTargets, target);

            foreach (JHY_HealthModule enemy in enemies)
            {
                int damage = GetSkillDamage(caster, damageScale);
                DealDamage(caster, enemy, damage);

                EnemyStatusReceiver.Get(enemy).Root(rootDuration);
            }
        }
    }
}
