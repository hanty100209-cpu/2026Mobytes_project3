using _00_Scripts.Modules;
using UnityEngine;

namespace _00_Scripts
{
    public class WeaponCannon : TowerWeapon
    {
        [SerializeField] private Bullet bulletPrefab;
        
        protected override void Attack(Enemy target, int damage)
        {
            Bullet bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0, 0, aimDir.z-90));
            Debug.Log(aimDir.z-90);
            bullet.Launch(target, damage);
        }
    }
}