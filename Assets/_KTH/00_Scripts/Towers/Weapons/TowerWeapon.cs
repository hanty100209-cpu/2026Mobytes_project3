using _00_Scripts.SO;
using UnityEngine;

namespace _00_Scripts
{
    public enum WeaponType { Cannon, Laser}
    public enum WeaponState { Idle, Attack }
    public abstract class TowerWeapon : MonoBehaviour
    {
        public WeaponType type;
        public WeaponState state;

        public Vector3 aimDir;
        [SerializeField] protected Transform firePoint;
        
        protected float attackInterval = 0.5f;
        protected int damage = 10;
        protected float nextAttackTime;
        
        public void SetWeapon(TowerLevelData data)
        {
            attackInterval = data.rate;
            damage = data.damage;
        }
        
        public virtual void TryAttack(Enemy target)
        {
            if (target == null) return;
            if (Time.time < nextAttackTime) return;

            Attack(target, damage);
            nextAttackTime = Time.time + attackInterval;
        }
        
        public void RotateToTarget(Transform target)
        {
            aimDir = target.eulerAngles;
        }
        
        protected abstract void Attack(Enemy target, int damage);
    }
}