using _00_Members._KTH._02_Scripts.Data;
using _00_Members._KTH._02_Scripts.Units;
using System.Collections.Generic;
using csiimnida.CSILib.SoundManager.RunTime;
using UnityEngine;
using _00_Members._Tutorial;
using _00_Members._JCY.Save;

using static TileMap_HTY;
using System;

public class TileCheckSpawn_HTY : MonoBehaviour
{
    private TileMap_HTY _tileMap;
    private TileHighlights_HTY _highlighter;
    public const int MaxUnits = 6;
    private List<UnitDataSO> _spawnList = new();
    

    private void Awake()
    {
        _tileMap = TileMap_HTY.Instance;
        _highlighter = GetComponent<TileHighlights_HTY>();
    }

    public bool CheckRange(UnitDataSO unit,bool canSpawn)
    {
        if (!canSpawn) return false;


        foreach (var cell in _highlighter._selectCellList)
        {
            if (_tileMap.GetCellData(cell).currentState == CellState.NotSpawn || _tileMap.GetCellData(cell).currentState == CellState.Unit)
                return false;

            CellState whatState = !unit.IsUnit ? CellState.Empty : CellState.Tower;

            if (_tileMap.GetCellData(cell).currentState != whatState)
                return false;
        }

        return true;
    }//현재 범위에서 설치 가능여부 확인

    public void SelectEnd(UnitDataSO unit,bool canSpawn)
    {
        bool placed = false;
        if (TutorialEvents.CanPlace(_highlighter._selectCellList) && CheckRange(unit, canSpawn))
        {
            if(unit.Role == Role.Wall)
            {
                const int wallPrice = 5;
                var wallet = ResourceManager.Instance;
                if (wallet.BattleCoins >= wallPrice && SpawnSomething(unit, CellState.Tower))
                    placed = wallet.SpendBattleCoins(wallPrice);
            }
            else
            {
                if (CheckTile(unit) && Utility_HTY.Instance.GetCanGo())
                {
                    CellState changeState = !unit.IsUnit ? CellState.Tower : CellState.Unit;
                    placed = SpawnSomething(unit, changeState);
                    if (!placed) _spawnList.Remove(unit);
                }
            }
        }
        if (placed)
            TutorialEvents.RaisePlaced(unit);
        if (!placed)
            SoundManager.Instance?.PlaySound("실패불가음");
        _highlighter.TilesReset();
        Utility_HTY.Instance.BakeNav();
    }//선택 끝내기(드롭 단계)

    public bool CheckTile(UnitDataSO unit)
    {
        if (_spawnList.Count < MaxUnits)
        {
            if (!_spawnList.Contains(unit))
            {
                _spawnList.Add(unit);
                return true;
            }
        }
        return false;
    }//중복 캐릭터 배치 방지 & 6명 제한

    public bool SpawnSomething(UnitDataSO unitData, CellState state)
        => SpawnSomething(unitData, state, _highlighter._selectCellList, true);

    private bool SpawnSomething(UnitDataSO unitData, CellState state, List<Vector2Int> cells, bool playSound)
    {
        GameObject prefab = unitData.Visual.Prefab;

        if (prefab == null)
        {
            Debug.LogError($"{unitData.name}에 배치할 프리팹이 없음.", unitData);
            return false;
        }

        if (cells.Count == 0) return false;

        Vector2Int targetCell = cells[0];
        Vector3 spawnWorldPos = TileMap_HTY.Instance.CellToWord(targetCell);

        float offset = state == CellState.Tower ? -0.5f : 0.35f;

        var towerObj = Instantiate(prefab, new Vector2(spawnWorldPos.x + 0.5f, spawnWorldPos.y +  offset) , Quaternion.identity);

        SpawnManager_HTY.Instance.AddSpawn(towerObj);

        bool hasUnit = towerObj.TryGetComponent(out Unit unit);
        if (unitData.IsUnit && !hasUnit)
        {
            Debug.LogError($"{prefab.name} 프리팹에 Unit 컴포넌트가 없습니다.", towerObj);
            Destroy(towerObj);
            return false;
        }

        if (hasUnit && !unit.Initialize(unitData))
        {
            Destroy(towerObj);
            return false;
        }
        foreach (var cell in cells)
            _tileMap.GetCellData(cell).currentState = state;

        if(unitData.IsUnit)
        {
            GiveUnitPosData(towerObj, spawnWorldPos);
            
            GiveUnitRangeData(towerObj);
        }

        // 이어하기 저장용 표시 (기준 좌표 = 2x2 영역 왼쪽 아래 칸 + (1, 1))
        towerObj.AddComponent<PlacedUnitMarker_JCY>().Init(unitData, targetCell + Vector2Int.one);

        Utility_HTY.Instance.BakeNav();
        if (playSound)
            SoundManager.Instance?.PlaySound(unitData.IsUnit ? "UnitBatch" : "WallBatch");
        return true;
    }

    // 이어하기: 저장된 위치에 하이라이트·드래그 없이 바로 배치
    public bool RestorePlacement(UnitDataSO unitData, Vector2Int anchor)
    {
        if (unitData == null) return false;

        var cells = new List<Vector2Int>(4);
        for (int x = 0; x < 2; x++)
        {
            for (int y = 0; y < 2; y++)
                cells.Add(new Vector2Int(anchor.x + x - 1, anchor.y + y - 1));
        }

        CellState needState = unitData.IsUnit ? CellState.Tower : CellState.Empty;
        foreach (var cell in cells)
        {
            var cellData = _tileMap.GetCellData(cell);
            if (cellData == null || cellData.currentState != needState)
                return false;
        }

        bool counted = unitData.Role != Role.Wall;
        if (counted && !CheckTile(unitData))
            return false;

        CellState changeState = unitData.IsUnit ? CellState.Unit : CellState.Tower;
        bool placed = SpawnSomething(unitData, changeState, cells, false);
        if (!placed && counted)
            _spawnList.Remove(unitData);
        return placed;
    }

    private void GiveUnitRangeData(GameObject unit)
    {
        GameObject range = Instantiate(Utility_HTY.Instance._attackRange, unit.transform);
        range.SetActive(false);
        GameObject addChild = unit.transform.GetChild(0).gameObject;
        var unitRange = addChild.AddComponent<UnitAttackRange_HTY>();
        unitRange.Init(range,unit.GetComponent<Unit>().AttackCompo);
    }

    public void GiveUnitPosData(GameObject unit,Vector3 cell)
    {
        GameObject addChild = unit.transform.GetChild(0).gameObject; 

        var unitChangeWall = addChild.AddComponent<UnitChangeWall_HTY>();
        var unitColl = addChild.AddComponent<CircleCollider2D>();
        unitColl.offset = new Vector2(0f, 0.38f);
        unitColl.radius = 0.48f;
        unitColl.isTrigger = true;
        unitChangeWall.InitData(cell,_highlighter);
    }
}
