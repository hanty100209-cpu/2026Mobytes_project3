using System.Collections.Generic;
using _KTH._02_Scripts.CoreLib;
using _KTH._02_Scripts.Loading;
using UnityEngine;

public class SkillUseManager_HTY : MonoSingleton<SkillUseManager_HTY>
{
    [Header("캐릭터 드래거 자동화")]
    public List<MapSkillSO_HTY> _skillList;
    public GameObject _unitPrefab;
    public Transform _dragerParent;
    public TileMap_HTY _tileMap;
    public StageData _stageData;

    [Header("타워 스포너")]
    [SerializeField] private List<MapSKillDrager_HTY> _skillDrager;
    [SerializeField] private TowerGhost_HTY _towerGhost;
    [SerializeField] private TileHighlights_HTY _highlight;

    public MapSkillSO_HTY _currentTower { get; private set; }
    public TileCheckSpawn_HTY _checkTile;

    public bool _canSpawn;

    private void Start()
    {
        _tileMap.Init(_stageData);
        Init();//테스트용임 so를 받고 어떤 맵인지 판별하여 스킬 세팅하기
        
    }

    public void Init()
    {
        foreach (var skill in _skillList)
        {
            GameObject drager = Instantiate(_unitPrefab, _dragerParent);
            MapSKillDrager_HTY dragCompo = drager.GetComponent<MapSKillDrager_HTY>();
            dragCompo._currentSkill = skill;
            _skillDrager.Add(dragCompo);
            ActionSetup(dragCompo);
        }

        _skillDrager.ForEach(ActionSetup);
    }

    public void ActionSetup(MapSKillDrager_HTY tower)
    {
        tower.OnSelec += SelectEnter;
        tower.OnChangePo += MoveRange;
        tower.OffSelec += SelectExit;
    }

    public void SelectEnter(MapSkillSO_HTY skill)
    {
        if (_currentTower != null) return;
        _canSpawn = false;
        _currentTower = skill;
        _towerGhost.ChangeImage(skill._icon);
        _towerGhost.ShowGhost();
    }

    public void MoveRange(Vector2Int skillPos)
    {
        _canSpawn = _highlight.ShowSkillHighlight(skillPos, _currentTower);
    }

    public void SelectExit(MapSkillSO_HTY skill)
    {
        //_checkTile.SelectEnd(skill, _canSpawn);
        _towerGhost.HideGhost();
        _currentTower = null;
        _canSpawn = false;
    }
}
