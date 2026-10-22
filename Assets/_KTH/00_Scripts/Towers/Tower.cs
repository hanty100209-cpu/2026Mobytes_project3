using System;
using _00_Scripts.SO;
using UnityEngine;

namespace _00_Scripts
{
    public class Tower : MonoBehaviour
    {
        private Action<int> OnLevelChanged;
        
        public int level;
        
        public TowerData towerData;
        public TowerWeapon weapon;

        public float range;
        public LayerMask whatIsEnemy;

        private void OnEnable() => OnLevelChanged += SetUp;
        private void OnDisable() => OnLevelChanged -= SetUp;

        private void Update()
        {
            RotateToTarget();
        }

        public void RotateToTarget()
        {
            Enemy target = FindFirstEnemy();

            if (!target) return;
            Vector2 direction = target.transform.position - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
            weapon.RotateToTarget(transform);
            weapon.TryAttack(target);
        }

        private Enemy FindFirstEnemy()
        {
            var hits = Physics2D.OverlapCircleAll(transform.position, range, whatIsEnemy);

            float maxDuration = 0;
            int maxCurrentIndex = 0;
            Enemy target = null;
            
            foreach (var firstEnemy in hits)
            {
                if (firstEnemy.TryGetComponent(out Enemy enemy))
                {
                    if (enemy.CurrentIndex < maxCurrentIndex) continue;
                    if (enemy.CurrentIndex == maxCurrentIndex && enemy.Percent < maxDuration) continue;
                    maxDuration = enemy.Percent;
                    maxCurrentIndex = enemy.CurrentIndex;
                    target = enemy;
                }
            }

            return target;
        }

        public void LevelUp()
        {
            level++;
            OnLevelChanged?.Invoke(level-1);
        }

        private void SetUp(int level)
        {
            var data = towerData.levelDataList[level];
            range = data.detectRange;
            weapon.SetWeapon(towerData.levelDataList[level]);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, range);
        }
    }
}