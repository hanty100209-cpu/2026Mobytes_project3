using _KTH.Sample_1._02.Scripts.Game.Combat.Enemies;

namespace _KTH.Sample_1._02.Scripts.Game.Combat.Towers.Weapons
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