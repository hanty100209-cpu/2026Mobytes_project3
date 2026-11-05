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
            if (_tileMap.GetCellData(cell).currentState==CellState.NotSpawn|| _tileMap.GetCellData(cell).currentState == CellState.Unit)
                return false;
            if (tower._isTower)//타워이면
            {
                if (_tileMap.GetCellData(cell).currentState != CellState.Empty)//비어있지않으면 안되고
                {
                    Debug.Log("not empty");
                    return false;
                }
            }
            else//유닛이라면
            {
                if (_tileMap.GetCellData(cell).currentState != CellState.Tower)//타워가 아니면 안된다
                {
                    Debug.Log("not tower");
                    return false;
                }

            }
        }

        return true;
    }//현재 범위에서 설치 가능여부 확인

    public void SelectEnd(TowerSO_HTY tower,bool canSpawn)
    {
        if (CheckRange(tower,canSpawn))
        {
            if (tower._isTower)
            {
                SpawnTower(tower);
            }
            else
            {
                SpawnUnit(tower);
            }
        }
        _highlighter.TilesReset();
    }//선택 끝내기(드롭 단계)

    public void SpawnTower(TowerSO_HTY tower)
    {
        foreach (var tile in _highlighter._selectCellList)
        {
            _tileMap.GetCellData(tile).currentState = CellState.Tower;
        }
        Instantiate(tower._towerPrefab, new Vector3Int((int)Utility_HTY.Instance._pointerPos.x, (int)Utility_HTY.Instance._pointerPos.y), Quaternion.identity);
    }//타워가 설치될 때 설치 상태변환

    public void SpawnUnit(TowerSO_HTY tower)
    {
        foreach (var tile in _highlighter._selectCellList)
        {
            _tileMap.GetCellData(tile).currentState = CellState.Unit;
        }
        Instantiate(tower._towerPrefab, new Vector3Int((int)Utility_HTY.Instance._pointerPos.x, (int)Utility_HTY.Instance._pointerPos.y), Quaternion.identity);
    }//유닛이 설치될 때 설치 상태변환
}
