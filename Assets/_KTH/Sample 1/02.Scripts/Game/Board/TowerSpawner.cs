using _KTH.Sample_1._02.Scripts.Game.Combat.Towers;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Game.Board
{
    public class TowerSpawner : MonoBehaviour
    {
        private Tower TowerPrefab;

        public void SetTower(Tower tower)
        {
            TowerPrefab = tower;
        }

        public void TrySpawnTower(Tile tile)
        {
            if (tile.HasTower) return;
            var tower = Instantiate(TowerPrefab, tile.transform.position, Quaternion.identity);
            tile.HasTowerCheck();
        }
    }
}