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
        _highlighter._selectCellList.ForEach(cell =>
        {
            _tileMap.GetCellData(cell).currentState = state;
        });
        Vector2 pointerPos = Utility_HTY.Instance._pointerPos;
        Instantiate(tower._towerPrefab, new Vector3Int((int)pointerPos.x, (int)pointerPos.y), Quaternion.identity);
        Utility_HTY.Instance.BakeNav();
    }//타워가 설치될 때 설치 상태변환
}
