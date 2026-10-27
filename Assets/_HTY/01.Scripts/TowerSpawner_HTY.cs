using UnityEngine;

public class TowerSpawner_HTY : MonoBehaviour
{
    [SerializeField] private GameObject _towerPrefab;

    public void TrySpawnTower(Transform tileTrm)
    {
        Tile_HTY tile = tileTrm.GetComponent<Tile_HTY>();

        if (tile._hasTower)
            return;

        tile._hasTower = true;
        Instantiate(_towerPrefab, tileTrm.position, Quaternion.identity);
    }
}
