using System.Collections;
using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    // 2003 파인 - 삼연사 / 2004 브라스 - 이연사: 적 1명에게 화살을 shotCount발 쏜다.
    // 화살은 그 유닛의 평타 이펙트를 그대로 쓴다.
    [CreateAssetMenu(fileName = "MultiShotSkill", menuName = "SO/Skill/2003 MultiShot")]
    public class MultiShotSkillSO : SkillDataSO
    {
        [SerializeField] private int shotCount = 3;
        [SerializeField] private float shotInterval = 0.12f;
        [SerializeField] private float damageScalePerShot = 0.7f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            // SO는 코루틴을 못 돌려서 유닛(MonoBehaviour)에서 돌린다
            caster.StartCoroutine(ShootRoutine(caster, target));
        }

        private IEnumerator ShootRoutine(Unit caster, JHY_HealthModule target)
        {
            for (int i = 0; i < shotCount; i++)
            {
                // 쏘는 도중 대상이 죽으면 다른 적을 찾는다
                if (target.IsDead) target = caster.AttackCompo.CheckRange();
                if (target == null) yield break;

                caster.AttackCompo.PlayAttackEffect(target.transform.position);
                DealDamage(caster, target, GetSkillDamage(caster, damageScalePerShot));

                yield return new WaitForSeconds(shotInterval);
            }
        }
    }
}
