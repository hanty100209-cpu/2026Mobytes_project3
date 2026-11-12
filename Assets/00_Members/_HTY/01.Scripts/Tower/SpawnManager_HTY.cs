using System.Collections.Generic;
using _KTH._02_Scripts.CoreLib;
using _KTH._02_Scripts.Loading;
using UnityEngine;

public class SpawnManager_HTY : MonoSingleton<SpawnManager_HTY>
{
    [Header("캐릭터 드래거 자동화")]
    public List<TowerSO_HTY> _towerList;
    public GameObject _unitPrefab;
    public Transform _dragerParent;

    [Header("타워 스포너")]
    [SerializeField] private List<TowerSpawn_HTY> _towerDrager;
    [SerializeField] private TowerGhost_HTY _towerGhost;
    [SerializeField] private TileHighlights_HTY _highlight;

    public TowerSO_HTY _currentTower { get; private set; }
    public TileCheckSpawn_HTY _checkTile;

    public bool _canSpawn;

    public void Init(StageData data)
    {
        _towerList.AddRange(data.unitDataList);
        
        foreach (var tower in _towerList)
        {
            GameObject drager = Instantiate(_unitPrefab, _dragerParent);
            TowerSpawn_HTY dragCompo = drager.GetComponent<TowerSpawn_HTY>();
            dragCompo._currentTower = tower;
            _towerDrager.Add(dragCompo);
            ActionSetup(dragCompo);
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
