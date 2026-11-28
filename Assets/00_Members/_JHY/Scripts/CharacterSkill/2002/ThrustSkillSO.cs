using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    // 2002 스칼렛 - 찌르기: 적 1명을 한 번 찌른다.
    [CreateAssetMenu(fileName = "ThrustSkill", menuName = "SO/Skill/2002 Thrust")]
    public class ThrustSkillSO : SkillDataSO
    {
        [SerializeField] private float damageScale = 1.8f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            DealDamage(caster, target, GetSkillDamage(caster, damageScale));
        }
    }
}
