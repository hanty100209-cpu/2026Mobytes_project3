using System.Collections;
using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "ChainLightningSkill", menuName = "SO/Skill/2014 ChainLightning")]
    public class ChainLightningSkillSO : SkillDataSO
    {
        [SerializeField] private float damageScale = 1.5f;
        [SerializeField] private int bounceCount = 2;
        [SerializeField] private float bounceRange = 2.5f;
        [SerializeField] private float damageFalloff = 0.7f;
        [SerializeField] private float bounceDelay = 0.12f;

        // [JCY 전투 연출] 번개가 튈 순서를 미리 따라가 본다 (실제 튀는 대상과 거의 같음)
        protected override void PlayCombatFx(Unit caster, JHY_HealthModule target)
        {
            List<JHY_HealthModule> chain = new List<JHY_HealthModule>();
            JHY_HealthModule current = target;
            for (int i = 0; i <= bounceCount && current != null; i++)
            {
                chain.Add(current);
                current = FindNextTarget(caster, current, chain);
            }
            JCY.CombatFX.JCY_CombatFxBridge.PlaySkill(caster, chain);
        }

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            caster.StartCoroutine(ChainRoutine(caster, target));
        }

        private IEnumerator ChainRoutine(Unit caster, JHY_HealthModule target)
        {
            List<JHY_HealthModule> hitEnemies = new List<JHY_HealthModule>();
            JHY_HealthModule current = target;
            float scale = damageScale;

            for (int i = 0; i <= bounceCount; i++)
            {
                if (caster.AttackCompo.IsPlacementDragging) yield break;

                hitEnemies.Add(current);

                PlaySkillEffect(current.transform.position, Vector2.right);

                int damage = GetSkillDamage(caster, scale);
                DealDamage(caster, current, damage);

                current = FindNextTarget(caster, current, hitEnemies);
                if (current == null) yield break;

                scale *= damageFalloff;
                yield return new WaitForSeconds(bounceDelay);
            }
        }

        private JHY_HealthModule FindNextTarget(Unit caster, JHY_HealthModule from, List<JHY_HealthModule> hitEnemies)
        {
            List<JHY_HealthModule> enemies = FindEnemies(caster, from.transform.position, bounceRange, 10);

            foreach (JHY_HealthModule enemy in enemies)
            {
                if (hitEnemies.Contains(enemy) == false)
                    return enemy;
            }

            return null;
        }
    }
}
