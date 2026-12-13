using _JHY.Scripts;
using _KTH._02_Scripts.CoreLib.Effect;
using _KTH._02_Scripts.CoreLib.Pool;
using System.Collections;
using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using UnityEngine;
using UnitData = _00_Members._KTH._02_Scripts.Data.UnitDataSO;
using _00_Members._KTH._02_Scripts.Data;
using _KTH._02_Scripts.UnitBuff;

namespace _00_Members._KTH._02_Scripts.Units.UnitComponent
{
    public abstract class UnitAttackBase : MonoBehaviour
    {
        public static readonly List<UnitAttackBase> ActiveUnits = new();

        protected float attackCoolTime;
        protected float attackRange;
        protected int attackDamage;
        protected int skillDamage;

        private bool initialized;
        private PoolItemSO attackEffect;
        private SkillDataSO skill;
        [SerializeField] private LayerMask whatIsEnemy;
        private Unit _owner;

        private int _attackCount;              

        private float _attackSpeedMultiplier = 1f;
        private float _attackSpeedEndTime;
        private float _nextSkillDamageMultiplier = 1f;

        public Unit Owner => _owner;
        public bool IsDealer { get; private set; }
        public bool IsPlacementDragging { get; set; }
        public LayerMask EnemyLayer => whatIsEnemy;
        public PoolItemSO AttackEffect => attackEffect;
        public SkillDataSO Skill => skill;

        private float ByproductMultiplier(ByproductBuff buff)
            => 1f + (_owner != null ? _owner.GetByproductBonus(buff) : 0f);
        public int AttackDamage
            => Mathf.RoundToInt(attackDamage * _mapSkillDamageMultiplier * ByproductMultiplier(ByproductBuff.AttackDamage));

        private float EffectiveAttackRange
            => attackRange * ByproductMultiplier(ByproductBuff.AttackRange);
        public int RemainingAttacksToSkill => skill == null ? 0 : Mathf.Max(0, skill.AttackCount - _attackCount);

        public float SkillBaseDamage
        {
            get
            {
                int baseDamage = skillDamage;
                if (baseDamage <= 0) baseDamage = attackDamage;

                return baseDamage * _nextSkillDamageMultiplier * ByproductMultiplier(ByproductBuff.SkillDamage);
            }
        }

        private float AttackSpeedMultiplier
            => (Time.time < _attackSpeedEndTime ? _attackSpeedMultiplier : 1f) * _mapSkillSpeedMultiplier
               * _treeSpeedMultiplier * ByproductMultiplier(ByproductBuff.AttackSpeed);

        private void OnEnable() => ActiveUnits.Add(this);
        private void OnDisable()
        {
            ActiveUnits.Remove(this);
        }

        public void Initialize(UnitData data, Unit unit)
        {
            _owner = unit;

            var stats = data.Combat.GetStats(data.CurrentLevel);
            skill = data.Combat.Skill;
            attackEffect = data.Visual.AttackEffect;
            attackCoolTime = stats.cooldown;
            attackRange = stats.range;
            attackDamage = stats.damage;
            skillDamage = stats.skillDamage;
            IsDealer = data.Role.ToString().Contains("Dealer");

            _attackCount = 0;
            initialized = true;
            AttackStart();
        }

        protected virtual void AttackStart()
        {
            StartCoroutine(AttackCoroutine());
        }

        private IEnumerator AttackCoroutine()
        {
            while (true)
            {
                float timer = 0f;
                while (timer < attackCoolTime || IsPlacementDragging)
                {
                    if (!IsPlacementDragging) timer += Time.deltaTime * AttackSpeedMultiplier;
                    yield return null;
                }

                JHY_HealthModule target = CheckRange();
                if (target == null) continue;

                var dir = transform.root.position - target.transform.position;
                _owner.RendererCompo.FlipController(dir.x);

                if (skill != null && _attackCount >= skill.AttackCount)
                {
                    _owner.RendererCompo.PlaySkill();
                    UseSkill(target);
                    continue;
                }

                _owner.RendererCompo.PlayAttack();
                // [JCY 전투 연출] 새 평타 연출이 나오면 예전 이펙트는 건너뛴다.
                int damage = AttackDamage;
                bool played = JCY.CombatFX.JCY_CombatFxBridge.PlayBasic(_owner, target, damage);
                if (!played) PlaySlash(target.transform.position);
                if (!played || !JCY.CombatFX.Pixel.JCY_CombatPlan.IsRanged(_owner.Data.ID))
                    target.GetDamage(gameObject, damage);
                _attackCount++;
            }
        }

        private void UseSkill(JHY_HealthModule target)
        {
            _attackCount = 0;
            skill.Use(_owner, target);
            _nextSkillDamageMultiplier = 1f; 
        }

        public void ReduceRemainingAttacks(int amount)
        {
            if (skill == null || amount <= 0) return;
            _attackCount = Mathf.Min(_attackCount + amount, skill.AttackCount);
        }

        public void ApplyAttackSpeedBuff(float multiplier, float duration)
        {
            if (Time.time >= _attackSpeedEndTime) _attackSpeedMultiplier = 1f;
            _attackSpeedMultiplier = Mathf.Max(_attackSpeedMultiplier, multiplier);
            _attackSpeedEndTime = Mathf.Max(_attackSpeedEndTime, Time.time + duration);
        }

        public void AddNextSkillDamageBonus(float bonus)
        {
            _nextSkillDamageMultiplier += bonus;
        }

        public void PlayAttackEffect(Vector3 targetPos)
        {
            // [JCY 전투 연출] 스킬 연출이 따로 그려지므로 예전 발사 이펙트는 건너뛴다.
            if (JCY.CombatFX.JCY_CombatFxBridge.Handles(_owner)) return;
            PlaySlash(targetPos, 2f / 12f);
        }

        private void PlaySlash(Vector3 targetPos, float launchDelay = 3f / 12f)
        {
            if (attackEffect == null) return;

            IPoolable item = PoolManager.Instance.Pop(attackEffect.ItemName);
            if (item == null) return;

            if (item is ProjectileEffect projectile)
            {
                if (projectile.UsesPixelVisual)
                {
                    projectile.Launch(_owner.RendererCompo.SpriteTransform, targetPos, launchDelay);
                    return;
                }
                projectile.Launch(transform, targetPos);
                return;
            }

            if (item is not EffectPlayer fx)
            {
                PoolManager.Instance.Push(item);
                return;
            }

            Vector2 dir = targetPos - transform.position;
            bool targetIsLeft = dir.x < 0f;

            float angle = Mathf.Atan2(dir.y, targetIsLeft ? -dir.x : dir.x) * Mathf.Rad2Deg;
            fx.transform.rotation = Quaternion.Euler(0f, targetIsLeft ? 180f : 0f, angle);
            fx.SetPositionAndPlay(_owner.CenterPosition);
        }

        public JHY_HealthModule CheckRange()
        {
            var hits = Physics2D.OverlapCircleAll(transform.position, EffectiveAttackRange, whatIsEnemy);


            Vector2 origin = transform.position;
            JHY_HealthModule closest = null;
            float closestDistance = float.PositiveInfinity;

            foreach (var hit in hits)
            {
                if (!hit.TryGetComponent(out JHY_HealthModule health)) continue;
                if (health.IsDead) continue;
                float distance = (hit.ClosestPoint(origin) - origin).sqrMagnitude;
                if (distance >= closestDistance) continue;

                closest = health;
                closestDistance = distance;
            }

            return closest;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }

        //맵 스킬 관련 영역
        private float _mapSkillDamageMultiplier = 1f;
        private float _mapSkillSpeedMultiplier = 1f;
        // 신목의 범위에서 벗어나도 직접 사용한 꽃 정령의 가호는 유지한다.
        private float _treeSpeedMultiplier = 1f;
        public void SetTreeSpeedMultiplier(float multiplier) => _treeSpeedMultiplier = multiplier;

        public void ApplyMapSkillBuff(float damageMultiplier, float speedMultiplier)
        {
            _mapSkillDamageMultiplier = damageMultiplier;
            _mapSkillSpeedMultiplier = speedMultiplier;
        }

        public void ResetMapSkillBuff()
        {
            _mapSkillDamageMultiplier = 1f;
            _mapSkillSpeedMultiplier = 1f;
        }

        public float GetRange() => EffectiveAttackRange;
    }
}
