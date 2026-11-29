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

        public override void Execute(Unit caster, JHY_HealthModule target)
        {
            caster.StartCoroutine(ChainRoutine(caster, target));
        }

        private IEnumerator ChainRoutine(Unit caster, JHY_HealthModule target)
        {
            var hitEnemies = new List<JHY_HealthModule>();
            JHY_HealthModule current = target;
            float scale = damageScale;

            for (int i = 0; i <= bounceCount; i++)
            {
                hitEnemies.Add(current);
                PlaySkillEffect(current.transform.position, Vector2.right);
                DealDamage(caster, current, GetSkillDamage(caster, scale));

                current = FindNextTarget(caster, current, hitEnemies);
                if (current == null) yield break;

                scale *= damageFalloff;
                yield return new WaitForSeconds(bounceDelay);
            }
        }

        private JHY_HealthModule FindNextTarget(Unit caster, JHY_HealthModule from, List<JHY_HealthModule> hitEnemies)
        {
            foreach (var enemy in FindEnemies(caster, from.transform.position, bounceRange, 10))
            {
                if (!hitEnemies.Contains(enemy)) return enemy;
            }
            return null;
        }
    }
}
