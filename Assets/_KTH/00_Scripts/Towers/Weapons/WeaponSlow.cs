using UnityEngine;

namespace _00_Scripts
{
    public class WeaponSlow : TowerWeapon
    {
        public float slowAmount;
        public float slowDuration;
        protected override void Attack(Enemy target, int damage)
        {
            target.HealthCompo.TakeDamage(damage);
            target.Slow(slowAmount, slowDuration);
        }
    }
}