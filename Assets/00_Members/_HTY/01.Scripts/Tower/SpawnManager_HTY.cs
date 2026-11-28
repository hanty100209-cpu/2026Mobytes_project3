using System.Collections.Generic;
using _KTH._02_Scripts.CoreLib;
using UnityEngine;

public class SpawnManager_HTY : MonoSingleton<SpawnManager_HTY>
{
    [Header("캐릭터 드래거 자동화")]
    public GameObject _unitPrefab;
    public Transform _dragerParent;

    [Header("타워 스포너")]
    [SerializeField] private List<TowerSpawn_HTY> _towerDrager;
    [SerializeField] private TowerGhost_HTY _towerGhost;
    [SerializeField] private TileHighlights_HTY _highlight;

    public TowerSO_HTY _currentTower { get; private set; }
    public TileCheckSpawn_HTY _checkTile;

    public bool _canSpawn;

    public void Init(IReadOnlyList<TowerSO_HTY> cards)
    {
        foreach (var tower in cards)
        {
            if (tower == null) continue;

            GameObject drager = Instantiate(_unitPrefab, _dragerParent);
            TowerSpawn_HTY dragCompo = drager.GetComponent<TowerSpawn_HTY>();
            dragCompo._currentTower = tower;
            dragCompo.Init();
            _towerDrager.Add(dragCompo);
        }

        _towerDrager.ForEach(ActionSetup);
    }

    public void ActionSetup(TowerSpawn_HTY tower)
    {
        tower.OnSelect += SelectEnter;
        tower.OnChangePos += MoveGhost;
        tower.OffSelect += SelectExit;
    }

    public void SelectEnter(TowerSO_HTY tower)
    {
        if (_currentTower != null) return;
        _canSpawn = false;
        _currentTower = tower;
        _towerGhost.ChangeImage(tower._towerSprite);
        _towerGhost.ShowGhost();
    }

    public void MoveGhost(Vector2Int towerPos)
    {
        _canSpawn = _highlight.ShowTowerHighlight(towerPos,_currentTower._towerSize,_currentTower._isTower);
    }

    public void SelectExit(TowerSO_HTY tower)
    {
        _checkTile.SelectEnd(tower,_canSpawn);
        _towerGhost.HideGhost();
        _currentTower = null;
        _canSpawn = false;
    }
}
