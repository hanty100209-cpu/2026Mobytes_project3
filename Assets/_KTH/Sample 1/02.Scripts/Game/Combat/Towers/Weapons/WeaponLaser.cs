using _KTH.Sample_1._02.Scripts.Game.Combat.Enemies;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Game.Combat.Towers.Weapons
{
    public class WeaponLaser : TowerWeapon
    {
        private LineRenderer lineRenderer;

        private void Awake()
        {
            lineRenderer = GetComponentInChildren<LineRenderer>();
            lineRenderer.useWorldSpace = true;
            lineRenderer.positionCount = 2;
        }

        public override void TryAttack(Enemy target)
        {
            if (target == null)
            {
                lineRenderer.enabled = false;
                return;
            }

            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, firePoint.position);
            lineRenderer.SetPosition(1, target.transform.position);

            base.TryAttack(target);
        }

        protected override void Attack(Enemy target, int damage)
        {
            target.HealthCompo.TakeDamage(damage);
        }
    }
}