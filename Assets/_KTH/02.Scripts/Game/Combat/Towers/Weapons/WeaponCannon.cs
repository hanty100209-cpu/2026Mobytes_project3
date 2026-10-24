using _00_Scripts.Combat.PoolingSystem;
using _00_Scripts.Combat.PoolingSystem.Data;
using _00_Scripts.Modules;
using UnityEngine;

namespace _00_Scripts
{
    public class WeaponCannon : TowerWeapon
    {
        [SerializeField] private Bullet bulletPrefab;
        protected override void Attack(Enemy target, int damage)
        {
            Bullet bullet = PoolManager.Instance.Pop(bulletPrefab.Item.ItemName) as Bullet;
            bullet.transform.position = firePoint.position;
            bullet.transform.rotation = Quaternion.Euler(0, 0, aimDir.z-90);
            bullet.Launch(target, damage);
        }
    }
}