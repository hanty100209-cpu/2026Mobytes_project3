using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;
namespace _00_Members._KTH._02_Scripts.Data
{
    // 2005 벨 - 재촉의 종: 아군 딜러 1명의 다음 스킬까지 남은 평타 횟수를 줄인다.
    [CreateAssetMenu(fileName = "BellSkill", menuName = "SO/Skill/2005 Bell")]
    public class BellSkillSO : SkillDataSO
    {
        [SerializeField] private float searchRadius = 6f;
        [SerializeField] private int reduceCount = 1;

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            // 스킬까지 평타가 남아 있는 딜러 중 가장 가까운 1명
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
