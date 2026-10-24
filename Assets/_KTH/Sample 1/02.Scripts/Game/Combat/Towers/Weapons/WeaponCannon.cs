using _KTH.Sample_1._02.Scripts.Game.Combat.Enemies;
using _KTH.Sample_1._02.Scripts.Modules.Pool;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Game.Combat.Towers.Weapons
{
    public class WeaponCannon : TowerWeapon
    {
        [SerializeField] private Bullet bulletPrefab;

        protected override void Attack(Enemy target, int damage)
        {
            var bullet = PoolManager.Instance.Pop(bulletPrefab.Item.ItemName) as Bullet;
            bullet.transform.position = firePoint.position;
            bullet.transform.rotation = Quaternion.Euler(0, 0, aimDir.z - 90);
            bullet.Launch(target, damage);
        }
    }
}