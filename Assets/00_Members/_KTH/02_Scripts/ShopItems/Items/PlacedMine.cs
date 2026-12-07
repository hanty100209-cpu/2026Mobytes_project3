using System.Collections;
using System.Collections.Generic;
using _JHY.Scripts;
using csiimnida.CSILib.SoundManager.RunTime;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.ShopItems.Items
{
    public class PlacedMine : MonoBehaviour
    {
        private TileMap_HTY.CellData cell;

        public void Init(TileMap_HTY.CellData cellData, Vector2 cellSize)
        {
            cell = cellData;
            cell.mine = this;
            StartCoroutine(WaitForEnemy(cellSize));
        }

        private IEnumerator WaitForEnemy(Vector2 cellSize)
        {
            var interval = new WaitForSeconds(0.1f);
            while (!HasEnemy(cellSize))
                yield return interval;

            yield return new WaitForSeconds(1f);

            SoundManager.Instance?.PlaySound("MineExplosion");
            var damaged = new HashSet<JHY_HealthModule>();
            foreach (var hit in Physics2D.OverlapBoxAll(transform.position, cellSize * 3f, 0f))
            {
                var health = GetLivingEnemyHealth(hit);
                if (health != null && damaged.Add(health))
                    health.GetDamage(gameObject, 20);
            }

            Destroy(gameObject);
        }

        private bool HasEnemy(Vector2 cellSize)
        {
            foreach (var hit in Physics2D.OverlapBoxAll(transform.position, cellSize, 0f))
            {
                if (GetLivingEnemyHealth(hit) != null) return true;
            }

            return false;
        }

        private static JHY_HealthModule GetLivingEnemyHealth(Collider2D hit)
        {
            var enemy = hit.GetComponentInParent<EnemyFSM>();
            if (enemy == null) return null;

            var health = enemy.HealthCompo;
            return health != null && !health.IsDead ? health : null;
        }

        private void OnDestroy()
        {
            if (cell != null && cell.mine == this)
                cell.mine = null;
        }
    }
}
