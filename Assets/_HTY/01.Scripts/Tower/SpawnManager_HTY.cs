using System.Collections.Generic;
using UnityEngine;

public class SpawnManager_HTY : MonoBehaviour
{
    public List<TowerSpawn_HTY> _towerDrager;
    public TowerGhost_HTY _towerGhost;
    [SerializeField] private TileHighlights_HTY _highlight;
    public TowerSO_HTY _currentTower { get; private set; }
    public TileCheckSpawn_HTY _checkTile;

    public bool _canSpawn;

    private void Start()
    {
        foreach(var drager in _towerDrager)
        {
            drager.OnSelect += SelectEnter;
            drager.OnChangePos += MoveGhost;
            drager.OffSelect += SelectExit;
        }
    }

    public void SelectEnter(TowerSO_HTY tower)
    {
        if (_currentTower != null) return;
        _canSpawn = false;
        _currentTower = tower;
        _towerGhost.ShowGhost();
    }

    public void MoveGhost(Vector2Int towerPos)
    {
        _canSpawn = _highlight.ShowHighlight(towerPos,_currentTower._towerSize,_currentTower._isTower);
    }

    public void SelectExit(TowerSO_HTY tower)
    {
        _checkTile.SelectEnd(tower,_canSpawn);
        _towerGhost.HideGhost();
        _currentTower = null;
        _canSpawn = false;
    }
}
