using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "BellSkill", menuName = "SO/Skill/2005 Bell")]
    public class BellSkillSO : SkillDataSO
    {
        [SerializeField] private float searchRadius = 6f;
        [SerializeField] private int reduceCount = 1;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            foreach (var ally in FindAllyDealers(caster, searchRadius))
            {
                if (ally.RemainingAttacksToSkill <= 0) continue;

                ally.ReduceRemainingAttacks(reduceCount);
                PlaySkillEffect(ally.transform.position, Vector2.right);
                return;
            }
        }
    }
}
