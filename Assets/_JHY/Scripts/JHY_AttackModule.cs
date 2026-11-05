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
        [SerializeField] private LayerMask whatIsBase;
        public bool isAttack { get; private set; }
        public void SetDefault(int damage,float attackcool,float attackRange)
        {
            _damage = damage;
            _attackCool = attackcool;
            _attackRange = attackRange;
        }
        public Collider2D FindTarget()
        {
            Collider2D col = Physics2D.OverlapCircle(transform.position, _attackRange, whatIsBase);
            return col;
        }
        public bool CanAttack()
        {
            return FindTarget() != null;
        }
        public void Attack(JHY_TowerHealth target)
        {
            if (Time.time < _lastAttackTime + _attackCool) return;
            _lastAttackTime = Time.time;

            Debug.Log("Tower Damage");
            target.GetDamage(gameObject, _damage);
        }
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.orange;
            Gizmos.DrawWireSphere(transform.position, _attackRange);
        }
    }

}