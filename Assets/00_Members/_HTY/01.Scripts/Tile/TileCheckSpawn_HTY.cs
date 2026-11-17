using _00_Members._KTH._02_Scripts.Units;
using UnityEngine;

using static TileMap_HTY;

public class TileCheckSpawn_HTY : MonoBehaviour
{
    private TileMap_HTY _tileMap;
    private TileHighlights_HTY _highlighter;

    private void Awake()
    {
        _tileMap = GetComponent<TileMap_HTY>();
        _highlighter = GetComponent<TileHighlights_HTY>();
    }


    public bool CheckRange(TowerSO_HTY tower,bool canSpawn)
    {
        if (!canSpawn) return false;


        foreach (var cell in _highlighter._selectCellList)
        {
            if (_tileMap.GetCellData(cell).currentState == CellState.NotSpawn || _tileMap.GetCellData(cell).currentState == CellState.Unit)
                return false;

            CellState whatState = tower._isTower ? CellState.Empty : CellState.Tower;

            if (_tileMap.GetCellData(cell).currentState != whatState)
                return false;
        }

        return true;
    }//현재 범위에서 설치 가능여부 확인

    public void SelectEnd(TowerSO_HTY tower,bool canSpawn)
    {
        if (CheckRange(tower, canSpawn))
        {
            CellState changeState = tower._isTower ? CellState.Tower : CellState.Unit;
            SpawnSomething(tower, changeState);
        }
        _highlighter.TilesReset();
    }//선택 끝내기(드롭 단계)

    public void SpawnSomething(TowerSO_HTY tower, CellState state)
    {
        if (tower._towerPrefab == null)
        {
            Debug.LogError($"{tower.name}에 배치할 프리팹이 연결되지 않았습니다.", tower);
            return;
        }

        Vector2 pointerPos = Utility_HTY.Instance._pointerPos;
        var towerObj = Instantiate(tower._towerPrefab, new Vector3Int((int)pointerPos.x, (int)pointerPos.y), Quaternion.identity);
        if (towerObj.TryGetComponent(out Unit unit) && !unit.Initialize(tower.data))
        {
            Destroy(towerObj);
            return;
        }

        foreach (var cell in _highlighter._selectCellList)
            _tileMap.GetCellData(cell).currentState = state;

        Utility_HTY.Instance.BakeNav();
    }//타워가 설치될 때 설치 상태변환
}
