using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using _KTH._02_Scripts.CoreLib.Effect;
using _KTH._02_Scripts.CoreLib.Pool;
using _KTH._02_Scripts.Data;
using UnityEngine;

namespace _JHY.Scripts
{
    using UnityEngine;

    public class JHY_AttackModule : MonoBehaviour
    {
        private int _damage;
        private float _attackRange;
        private float _attackCool;
        private float _lastAttackTime;
        private Animator _animator;
        private PoolItemSO _attackEffect;

        private void Awake()
        {
            _animator = GetComponentInChildren<Animator>();
        }

        public void SetDefault(EnemyData data)
        {
            _damage = data.Damage;
            _attackCool = data.AttackCool;
            _attackRange = data.AttackRange;
            _attackEffect = data.AttackEffect;
        }
        public void Attack(JHY_HealthModule target)
        {
            if (Time.time < _lastAttackTime + _attackCool) return;
            _lastAttackTime = Time.time;

            if (_animator != null)
                _animator.SetTrigger("Attack");

            PlayAttackEffect(target);
            target.GetDamage(gameObject, _damage);
        }

        private void PlayAttackEffect(JHY_HealthModule target)
        {
            if (_attackEffect == null || target == null) return;

            IPoolable item = PoolManager.Instance.Pop(_attackEffect.ItemName);
            if (item == null) return;
            if (item is not EffectPlayer fx)
            {
                PoolManager.Instance.Push(item);
                return;
            }

            Vector2 origin = transform.position;
            Vector2 targetPos = target.TryGetComponent(out Collider2D col) ? col.ClosestPoint(origin) : (Vector2)target.transform.position;
            Vector2 dir = targetPos - origin;
            if (dir.sqrMagnitude < 0.0001f) dir = (Vector2)target.transform.position - origin;
            if (dir.sqrMagnitude < 0.0001f) dir = Vector2.down;

            bool targetIsLeft = dir.x < 0f;
            float angle = Mathf.Atan2(dir.y, targetIsLeft ? -dir.x : dir.x) * Mathf.Rad2Deg;
            fx.transform.rotation = Quaternion.Euler(0f, targetIsLeft ? 180f : 0f, angle);
            fx.SetPositionAndPlay(transform.position);
        }
        
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.orange;
            Gizmos.DrawWireSphere(transform.position, _attackRange);
        }
    }

}
