using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    // 2017 코퍼 - 깊은 찌르기: 적 1명을 깊게 찌른다.
    [CreateAssetMenu(fileName = "DeepThrustSkill", menuName = "SO/Skill/2017 DeepThrust")]
    public class DeepThrustSkillSO : SkillDataSO
    {
        [SerializeField] private float damageScale = 2.5f;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            DealDamage(caster, target, GetSkillDamage(caster, damageScale));
        }
    }
}
