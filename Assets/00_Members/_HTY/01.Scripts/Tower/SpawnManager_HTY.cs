using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Data;
using _KTH._02_Scripts.CoreLib;
using UnityEngine;

public class SpawnManager_HTY : MonoSingleton<SpawnManager_HTY>
{
    [Header("캐릭터 드래거 자동화")]
    public GameObject _unitPrefab;
    public Transform _dragerParent;

    [Header("타워 스포너")]
    [SerializeField] private List<UnitSpawn_HTY> _towerDrager;
    [SerializeField] private TowerGhost_HTY _towerGhost;
    [SerializeField] private TileHighlights_HTY _highlight;

    public UnitDataSO _currentUnit { get; private set; }
    public TileCheckSpawn_HTY _checkTile;

    public bool _canSpawn;

    public void Init(IReadOnlyList<UnitDataSO> cards)
    {
        foreach (var unit in cards)
        {
            if (unit == null) continue;

            GameObject drager = Instantiate(_unitPrefab, _dragerParent);
            UnitSpawn_HTY dragCompo = drager.GetComponent<UnitSpawn_HTY>();
            dragCompo._currentUnit = unit;
            dragCompo.Init();
            _towerDrager.Add(dragCompo);
        }

        _towerDrager.ForEach(ActionSetup);
    }

    public void ActionSetup(UnitSpawn_HTY unit)
    {
        unit.OnSelect += SelectEnter;
        unit.OnChangePos += MoveGhost;
        unit.OffSelect += SelectExit;
    }

    public void SelectEnter(UnitDataSO unit)
    {
        if (_currentUnit != null) return;
        _canSpawn = false;
        _currentUnit = unit;
        _towerGhost.ChangeImage(unit.Visual.VisualSprite);
        _towerGhost.ShowGhost();
    }

    public void MoveGhost(Vector2Int unitPos)
    {
        _canSpawn = _highlight.ShowTowerHighlight(unitPos,new Vector2Int(2,2), !_currentUnit.IsUnit);
        Utility_HTY.Instance.BakeNav();
    }

    public void SelectExit(UnitDataSO unit)
    {
        _checkTile.SelectEnd(unit,_canSpawn);
        _towerGhost.HideGhost();
        _currentUnit = null;
        _canSpawn = false;
    }
}
