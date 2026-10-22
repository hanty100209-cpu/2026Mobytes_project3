using UnityEngine;

namespace _00_Scripts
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
            Tower tower = Instantiate(TowerPrefab, tile.transform.position, Quaternion.identity);
            tile.HasTowerCheck();
        }
    }
}