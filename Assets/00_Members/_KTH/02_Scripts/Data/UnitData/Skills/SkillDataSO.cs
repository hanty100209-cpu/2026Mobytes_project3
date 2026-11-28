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
    // 스킬 이펙트를 어디에서 재생할지
    public enum SkillEffectAnchor
    {
        Target, // 공격 대상 위치
        Caster, // 시전 유닛 위치 (대상 방향으로 회전)
        None    // 스킬 스크립트에서 직접 PlaySkillEffect 호출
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

        // UnitAttackBase가 스킬을 쓸 때 호출한다. 이펙트 재생 → 스킬 효과 순서.
        public void Use(Unit caster, JHY_HealthModule target)
        {
            if (caster == null || target == null) return;

            Vector2 dir = target.transform.position - caster.transform.position;
            if (EffectAnchor == SkillEffectAnchor.Target)
                PlaySkillEffect(target.transform.position, dir);
            else if (EffectAnchor == SkillEffectAnchor.Caster)
                PlaySkillEffect(caster.AttackCompo.transform.position, dir);

            Execute(caster, target);
        }

        public abstract void Execute(Unit caster, JHY_HealthModule target);

        // skillPrefabs를 풀에서 꺼내서 재생한다. (평타 이펙트와 같은 방식)
        public void PlaySkillEffect(Vector3 position, Vector2 dir)
        {
            if (skillPrefabs == null) return;

            var effectPrefab = skillPrefabs.GetComponent<EffectPlayer>();
            if (effectPrefab == null) return;

            var fx = PoolManager.Instance.Pop(effectPrefab.Item.ItemName) as EffectPlayer;
            if (fx == null) return;

            // 왼쪽을 볼 때는 Y축 180도 반전
            bool isLeft = dir.x < 0f;
            float angle = Mathf.Atan2(dir.y, isLeft ? -dir.x : dir.x) * Mathf.Rad2Deg;
            fx.transform.rotation = Quaternion.Euler(0f, isLeft ? 180f : 0f, angle);
            fx.SetPositionAndPlay(position);
        }

        // ---------- 스킬 스크립트에서 쓰는 함수 ----------

        // 스킬 피해량 = 기본 피해 × 배율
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

        // center 주변 radius 안의 적을 가까운 순서로 최대 maxCount명 찾는다. first는 항상 첫 번째.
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

        // 맵에 살아 있는 모든 적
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

        // 시전자 주변 radius 안의 아군 딜러를 가까운 순서로 (자기 자신 제외)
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
