using System.Collections;
using _JHY.Scripts;
using UnityEngine;
using UnitData = _00_Members._KTH._02_Scripts.Data.UnitDataSO;

namespace _00_Members._KTH._02_Scripts.Units.UnitComponent
{
    public abstract class UnitAttackBase : MonoBehaviour
    {
        protected float attackCoolTime;
        protected float attackRange;
        protected int attackDamage;

        private bool initialized;
        
        [SerializeField] private LayerMask whatIsEnemy;

        private Unit _owner;
        
        public void Initialize(UnitData data, Unit unit)
        {
            _owner = unit;
            
            var stats = data.Combat.GetStats(data.CurrentLevel);
            attackCoolTime = stats.cooldown;
            attackRange = stats.range;
            attackDamage = stats.damage;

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
                yield return new WaitForSeconds(attackCoolTime);
                
                JHY_HealthModule target = CheckRange();
                if (target == null) continue;

                var dir = transform.root.position - target.transform.position;
                _owner.RendererCompo.FlipController(dir.x);
                _owner.RendererCompo.PlayAttack();
                
                target.GetDamage(gameObject, attackDamage);
            }
        }

        public JHY_HealthModule CheckRange()
        {
            var hits = Physics2D.OverlapCircleAll(transform.position, attackRange, whatIsEnemy);

            Vector2 origin = transform.position;
            JHY_HealthModule closest = null;
            float closestDistance = float.PositiveInfinity;
            
            foreach (var hit in hits)
            {
                if (!hit.TryGetComponent(out JHY_HealthModule health)) return null;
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
