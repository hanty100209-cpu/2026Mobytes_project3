using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TowerSpawner_HTY : MonoBehaviour
{
    public TileMap_HTY _tileMap;
    public List<TowerSpawn_HTY> _towerDrager;
    public TowerGhost_HTY _towerGhost;

    private void Start()
    {
        foreach(var drager in _towerDrager)
        {
            drager.OnChangePos += MoveGhost;
            drager.SelectMode += SelectMode;
        }
    }

    public void MoveGhost(Vector2Int towerPos,TowerSO_HTY _towerData)
    {
        //_towerGhost._ghostTrm.position = (Vector3Int)towerPos;
        _tileMap.ShowSelectCell(towerPos,_towerData._towerSize);
    }

    public void TrySpawnTower(Vector2Int _towerPos, Vector2Int _towerSize)
    {
        TileMap_HTY tile = GetComponent<TileMap_HTY>();
        tile.ShowSelectCell(_towerPos,_towerSize);
    }

    public void SelectMode(bool SelectMode, TowerSO_HTY _towerSO)
    {
        if (SelectMode)
        {
            _towerGhost.ShowGhost();
        }
        else
        {
            if (_tileMap.CheckRange())
            {
                Instantiate(_towerSO._towerPrefab, _towerGhost.transform.position, Quaternion.identity);
            }
            _tileMap.SelectEnd();
            _towerGhost.HideGhost();
        }
    }
}
