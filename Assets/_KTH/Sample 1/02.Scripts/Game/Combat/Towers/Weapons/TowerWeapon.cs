using _KTH.Sample_1._02.Scripts.Data;
using _KTH.Sample_1._02.Scripts.Game.Combat.Enemies;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Game.Combat.Towers.Weapons
{
    public enum WeaponType
    {
        Cannon,
        Laser,
        Slow
    }

    public enum WeaponState
    {
        Idle,
        Attack
    }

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
        
        public virtual void TryAttack(Collider2D[] targets)
        {
            if (targets == null) return;
            if (Time.time < nextAttackTime) return;

            foreach (var target in targets)
            {
                if (target.TryGetComponent(out Enemy enemy))
                {
                    Attack(enemy, damage);
                }
            }
            nextAttackTime = Time.time + attackInterval;
        }

        public void RotateToTarget(Transform target)
        {
            aimDir = target.eulerAngles;
        }

        protected abstract void Attack(Enemy target, int damage);
    }
}