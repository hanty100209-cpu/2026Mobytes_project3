using System.Collections.Generic;
using System.Linq;
using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using _00_Members._KTH._02_Scripts.Units;
using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using _JHY.Scripts;
using _KTH._02_Scripts.CoreLib.Effect;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    public enum SkillEffectAnchor
    {
        Target,
        Caster, 
        None    
    }

    public abstract class SkillDataSO : ScriptableObject
    {
        [field: SerializeField] public string DisplayName { get; private set; }
        [field: SerializeField, TextArea] public string Description { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }

        [Header("Attack Pattern")]
        [field: SerializeField] public int AttackCount { get; private set; } = 3;

        [Header("Effect")]
        [field: SerializeField] public GameObject skillPrefabs;
        [field: SerializeField] public SkillEffectAnchor EffectAnchor { get; private set; } = SkillEffectAnchor.Target;
        [field: SerializeField] public bool RotateEffectToTarget { get; private set; } = true;
        [field: SerializeField] public bool AnchorShaderToCaster { get; private set; }

        public void Use(Unit caster, JHY_HealthModule target)
        {
            if (caster == null || target == null) return;

            // [JCY 전투 연출] 새 스킬 연출이 있으면 그것을 쓰고, 예전 이펙트 프리팹은 건너뛴다.
            // 대상을 고르는 일은 Execute 보다 먼저 해야 한다 (종 스킬처럼 Execute 가 상태를 바꾸므로).
            _useJcyFx = JCY.CombatFX.JCY_CombatFxBridge.Handles(caster);
            if (_useJcyFx)
            {
                if (TryPlayProjectile(caster, target)) return;
                PlayCombatFx(caster, target);
            }
            else
            {
                Vector2 dir = target.transform.position - caster.transform.position;
                if (EffectAnchor == SkillEffectAnchor.Target)
                    PlaySkillEffect(target.transform.position, dir, shaderOrigin: AnchorShaderToCaster ? caster.CenterPosition : null);
                else if (EffectAnchor == SkillEffectAnchor.Caster)
                    PlaySkillEffect(caster.CenterPosition, dir);
            }

            Execute(caster, target);
        }

        protected virtual bool TryPlayProjectile(Unit caster, JHY_HealthModule target) => false;

        public abstract void Execute(Unit caster, JHY_HealthModule target);

        // ---------------------------------------------------------------- [JCY 전투 연출]

        [System.NonSerialized] private bool _useJcyFx;

        /// <summary>
        /// 새 스킬 연출을 재생한다. 기본은 주 대상 한 명.
        /// 여러 명을 맞히거나 아군에게 쓰는 스킬은 Execute 와 같은 방법으로 대상을 골라 넘기도록 덮어쓴다.
        /// </summary>
        protected virtual void PlayCombatFx(Unit caster, JHY_HealthModule target)
        {
            JCY.CombatFX.JCY_CombatFxBridge.PlaySkill(caster, new[] { target });
        }

        public void PlaySkillEffect(Vector3 position, Vector2 dir, float visualScale = 1f, bool impactOnly = false, Vector3? shaderOrigin = null)
        {
            if (_useJcyFx && JCY.CombatFX.JCY_CombatFxBridge.IsActive) return; // [JCY 전투 연출] 예전 이펙트 끄기
            if (skillPrefabs == null) return;

            var effectPrefab = skillPrefabs.GetComponent<EffectPlayer>();
            if (effectPrefab == null) return;

            var fx = PoolManager.Instance.Pop(effectPrefab.Item.ItemName) as EffectPlayer;
            if (fx == null) return;

            if (!RotateEffectToTarget) dir = Vector2.right;

            bool isLeft = dir.x < 0f;
            float angle = Mathf.Atan2(dir.y, isLeft ? -dir.x : dir.x) * Mathf.Rad2Deg;
            fx.transform.rotation = Quaternion.Euler(0f, isLeft ? 180f : 0f, angle);
            fx.SetPositionAndPlay(position, visualScale, impactOnly, shaderOrigin);
        }

        protected int GetSkillDamage(Unit caster, float scale)
        {
            int damage = Mathf.RoundToInt(caster.AttackCompo.SkillBaseDamage * scale);
            return Mathf.Max(1, damage);
        }

        protected void DealDamage(Unit caster, JHY_HealthModule target, int damage)
        {
            if (target == null || target.IsDead) return;
            target.GetDamage(caster.gameObject, damage);
        }

        protected List<JHY_HealthModule> FindEnemies(Unit caster, Vector3 center, float radius, int maxCount, JHY_HealthModule first = null)
        {
            var result = new List<JHY_HealthModule>();
            if (first != null) result.Add(first);

            var hits = Physics2D.OverlapCircleAll(center, radius, caster.AttackCompo.EnemyLayer)
                .OrderBy(hit => Vector2.Distance(center, hit.transform.position));

            foreach (var hit in hits)
            {
                if (result.Count >= maxCount) break;
                if (!hit.TryGetComponent(out JHY_HealthModule health)) continue;
                if (health.IsDead || result.Contains(health)) continue;

                result.Add(health);
            }
            return result;
        }

        protected List<JHY_HealthModule> FindAllEnemies()
        {
            var result = new List<JHY_HealthModule>();
            foreach (var enemy in FindObjectsByType<EnemyFSM>(FindObjectsSortMode.None))
            {
                if (enemy.HealthCompo == null || enemy.HealthCompo.IsDead) continue;
                result.Add(enemy.HealthCompo);
            }
            return result;
        }

        protected List<UnitAttackBase> FindAllyDealers(Unit caster, float radius)
        {
            var result = new List<UnitAttackBase>();
            foreach (var ally in UnitAttackBase.ActiveUnits)
            {
                if (ally == null || !ally.IsDealer || ally == caster.AttackCompo) continue;

                float distance = Vector2.Distance(caster.transform.position, ally.transform.position);
                if (distance > radius) continue;

                result.Add(ally);
            }
            return result.OrderBy(ally => Vector2.Distance(caster.transform.position, ally.transform.position)).ToList();
        }
    }
}
