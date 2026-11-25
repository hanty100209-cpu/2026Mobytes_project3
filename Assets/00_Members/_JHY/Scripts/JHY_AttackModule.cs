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

        private void Awake()
        {
            _animator = GetComponentInChildren<Animator>();
        }

        public void SetDefault(EnemyData data)
        {
            _damage = data.Damage;
            _attackCool = data.AttackCool;
            _attackRange = data.AttackRange;
        }
        public void Attack(JHY_HealthModule target)
        {
            if (Time.time < _lastAttackTime + _attackCool) return;
            _lastAttackTime = Time.time;

            if (_animator != null)
                _animator.SetTrigger("Attack");

            target.GetDamage(gameObject, _damage);
        }
        
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.orange;
            Gizmos.DrawWireSphere(transform.position, _attackRange);
        }
    }

}
