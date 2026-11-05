using System.Collections.Generic;
using UnityEngine;

public class SpawnManager_HTY : MonoBehaviour
{
    [Header("캐릭터 드래거 자동화")]
    public SpawnTowerListSO _towerList;
    public GameObject _unitPrefab;
    public Transform _dragerParent;

    [Header("타워 스포너")]
    [SerializeField] private List<TowerSpawn_HTY> _towerDrager;
    [SerializeField] private TowerGhost_HTY _towerGhost;
    [SerializeField] private TileHighlights_HTY _highlight;
    public TowerSO_HTY _currentTower { get; private set; }
    public TileCheckSpawn_HTY _checkTile;

    public bool _canSpawn;

    private void Start()
    {
        foreach(var tower in _towerList._towerList)
        {
            GameObject drager = Instantiate(_unitPrefab);
            TowerSpawn_HTY dragCompo = drager.GetComponent<TowerSpawn_HTY>();
            dragCompo._currentTower = tower;
            _towerDrager.Add(dragCompo);
            drager.transform.parent = _dragerParent;


            dragCompo.OnSelect += SelectEnter;
            dragCompo.OnChangePos += MoveGhost;
            dragCompo.OffSelect += SelectExit;
        }

        foreach(var tower in _towerDrager)
        {
            tower.OnSelect += SelectEnter;
            tower.OnChangePos += MoveGhost;
            tower.OffSelect += SelectExit;
        }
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
