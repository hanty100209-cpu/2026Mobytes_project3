using _JHY.Scripts;
using _KTH._02_Scripts.CoreLib.Effect;
using _KTH._02_Scripts.CoreLib.Pool;
using System.Collections;
using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using UnityEngine;
using UnitData = _00_Members._KTH._02_Scripts.Data.UnitDataSO;
using _00_Members._KTH._02_Scripts.Data;

namespace _00_Members._KTH._02_Scripts.Units.UnitComponent
{
    public abstract class UnitAttackBase : MonoBehaviour
    {
        // 버프 스킬(2005, 2009, 2010, 2016)이 아군을 찾을 때 사용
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
        public LayerMask EnemyLayer => whatIsEnemy;
        public int AttackDamage => attackDamage;
        public PoolItemSO AttackEffect => attackEffect;
        public SkillDataSO Skill => skill;

        // 스킬 기본 피해량: skillDamage가 비어 있으면(0) 평타 피해를 쓰고, (다음 스킬 피해 버프 * 스킬 버프)를 곱한다.
        public float SkillBaseDamage => (skillDamage > 0 ? skillDamage : attackDamage) * _nextSkillDamageMultiplier * _mapSkillAttackBuff;

        // 다음 스킬까지 남은 평타 횟수
        public int RemainingAttacksToSkill => skill == null ? 0 : Mathf.Max(0, skill.AttackCount - _attackCount);

        private float AttackSpeedMultiplier => Time.time < _attackSpeedEndTime ? _attackSpeedMultiplier : 1f;

        private void OnEnable() => ActiveUnits.Add(this);
        private void OnDisable() => ActiveUnits.Remove(this);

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

        // 평타를 skill.AttackCount번 하면 그 다음 공격 차례에 스킬을 쓴다.
        private IEnumerator AttackCoroutine()
        {
            while (true)
            {
                // 공격 속도 버프가 있으면 쿨타임이 그만큼 빨리 찬다
                float timer = 0f;
                while (timer < attackCoolTime)
                {
                    timer += Time.deltaTime * AttackSpeedMultiplier * _mapSkillSpeedBuff;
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
                PlaySlash(target.transform.position);
                target.GetDamage(gameObject, attackDamage);
                _attackCount++;
            }
        }

        private void UseSkill(JHY_HealthModule target)
        {
            _attackCount = 0;
            skill.Use(_owner, target);
            _nextSkillDamageMultiplier = 1f; // 다음 스킬 피해 버프는 한 번 쓰면 사라짐
        }

        // ---------- 버프 API ----------

        // 다음 스킬까지 남은 평타 횟수를 amount만큼 줄인다 (2005, 2016)
        public void ReduceRemainingAttacks(int amount)
        {
            if (skill == null || amount <= 0) return;
            _attackCount = Mathf.Min(_attackCount + amount, skill.AttackCount);
        }

        // 공격 속도 배율 버프 (2009, 2016). 더 강한 배율이 우선, 시간은 갱신
        public void ApplyAttackSpeedBuff(float multiplier, float duration)
        {
            if (Time.time >= _attackSpeedEndTime) _attackSpeedMultiplier = 1f;
            _attackSpeedMultiplier = Mathf.Max(_attackSpeedMultiplier, multiplier);
            _attackSpeedEndTime = Mathf.Max(_attackSpeedEndTime, Time.time + duration);
        }

        // 다음 스킬 피해 증가 (2010, 2016). bonus 0.3 = +30%, 여러 번 받으면 더해진다
        public void AddNextSkillDamageBonus(float bonus)
        {
            _nextSkillDamageMultiplier += bonus;
        }

        //----------- 맵 스킬 버프-----

        public float _mapSkillAttackBuff = 1;
        public float _mapSkillSpeedBuff = 1;
        public void ApplyAttacksMapBuff(float multiplier) => _mapSkillAttackBuff = multiplier;
        public void ApplySpeedMapBuff(float multiplier)=> _mapSkillSpeedBuff = multiplier;

        // ---------- 이펙트 ----------

        // 평타 이펙트를 targetPos 방향으로 재생 (다연사 스킬에서도 사용)
        public void PlayAttackEffect(Vector3 targetPos) => PlaySlash(targetPos);

        private void PlaySlash(Vector3 targetPos)
        {
            if (attackEffect == null) return;

            IPoolable item = PoolManager.Instance.Pop(attackEffect.ItemName);
            if (item == null) return;

            // 원거리: 투사체가 타겟까지 날아간다(연출 전용, 데미지는 즉시 처리)
            if (item is ProjectileEffect projectile)
            {
                projectile.Launch(transform.position, targetPos);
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
            fx.SetPositionAndPlay(transform.position);
        }

        public JHY_HealthModule CheckRange()
        {
            var hits = Physics2D.OverlapCircleAll(transform.position, attackRange, whatIsEnemy);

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
    }
}
