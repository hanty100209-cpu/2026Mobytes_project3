using System.Collections;
using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "MultiShotSkill", menuName = "SO/Skill/2003 MultiShot")]
    public class MultiShotSkillSO : SkillDataSO
    {
        [SerializeField] private int shotCount = 3;
        [SerializeField] private float shotInterval = 0.12f;
        [SerializeField] private float damageScalePerShot = 0.7f;

        protected override bool TryPlayProjectile(Unit caster, JHY_HealthModule target)
        {
            int damage = GetSkillDamage(caster, damageScalePerShot);
            return JCY.CombatFX.JCY_CombatFxBridge.PlaySkill(caster, new[] { target }, _ => damage);
        }

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            caster.StartCoroutine(ShootRoutine(caster, target));
        }

        private IEnumerator ShootRoutine(Unit caster, JHY_HealthModule target)
        {
            for (int i = 0; i < shotCount; i++)
            {
                if (caster.AttackCompo.IsPlacementDragging) yield break;

                if (target.IsDead)
                    target = caster.AttackCompo.CheckRange();

                if (target == null) yield break;

                caster.AttackCompo.PlayAttackEffect(target.transform.position);

                int damage = GetSkillDamage(caster, damageScalePerShot);
                DealDamage(caster, target, damage);

                yield return new WaitForSeconds(shotInterval);
            }
        }
    }
}
