using System;
using _KTH.Sample_1._02.Scripts.Data;
using _KTH.Sample_1._02.Scripts.Game.Combat.Enemies;
using _KTH.Sample_1._02.Scripts.Game.Combat.Towers.Weapons;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Game.Combat.Towers
{
    public class Tower : MonoBehaviour
    {
        public int level;

        public TowerData towerData;
        public TowerWeapon weapon;

        public float range;
        public LayerMask whatIsEnemy;
        private Action<int> OnLevelChanged;

        private void Update()
        {
            RotateToTarget();
        }

        private void OnEnable()
        {
            OnLevelChanged += SetUp;
        }

        private void OnDisable()
        {
            OnLevelChanged -= SetUp;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, range);
        }

        public void RotateToTarget()
        {
            var target = FindFirstEnemy();
            var targets = FindAllEnemies();
            switch (weapon.type)
            {
                case WeaponType.Cannon:
                    weapon.TryAttack(target);
                    break;
                case WeaponType.Laser:
                    weapon.TryAttack(target);
                    break;
                case WeaponType.Slow:
                    weapon.TryAttack(targets);
                    break;
            }
            if (!target) return;
            Vector2 direction = target.transform.position - transform.position;
            var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
            weapon.RotateToTarget(transform);
        }

        private Enemy FindFirstEnemy()
        {
            var hits = Physics2D.OverlapCircleAll(transform.position, range, whatIsEnemy);

            float maxDuration = 0;
            var maxCurrentIndex = 0;
            Enemy target = null;

            foreach (var firstEnemy in hits)
                if (firstEnemy.TryGetComponent(out Enemy enemy))
                {
                    if (enemy.CurrentIndex < maxCurrentIndex) continue;
                    if (enemy.CurrentIndex == maxCurrentIndex && enemy.Percent < maxDuration) continue;
                    maxDuration = enemy.Percent;
                    maxCurrentIndex = enemy.CurrentIndex;
                    target = enemy;
                }

            return target;
        }

        private Collider2D[] FindAllEnemies()
        {
            return Physics2D.OverlapCircleAll(transform.position, range, whatIsEnemy);;
        }

        public void LevelUp()
        {
            level++;
            OnLevelChanged?.Invoke(level - 1);
        }

        private void SetUp(int level)
        {
            var data = towerData.levelDataList[level];
            range = data.detectRange;
            weapon.SetWeapon(towerData.levelDataList[level]);
        }
    }
}