using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

using static TileMap_HTY;

public class TileHighlights_HTY : MonoBehaviour
{
    [SerializeField] private TileBase _canSpawnTile;
    [SerializeField] private TileBase _notSpawnTile;
    private TileMap_HTY _tileMap;

    public List<Vector2Int> _selectCellList { get; private set; } = new();

    private void Awake()
    {
        _tileMap = GetComponent<TileMap_HTY>();
    }

    public bool ShowTowerHighlight(Vector2Int _towerPos, Vector2Int _towerSize, bool _isTower)
    {
        TilesReset();
        for (int x = 0; _towerSize.x > x; x++)
        {
            for (int y = 0; _towerSize.y > y; y++)
            {
                int tileX = (int)Utility_HTY.Instance._pointerPos.x + x - 1;
                int tileY = (int)Utility_HTY.Instance._pointerPos.y + y - 1;
                Vector2Int tilePos = new Vector2Int(tileX, tileY);

                CellData cellData = _tileMap.GetCellData(tilePos);

                if (cellData == null)//정보를 못갖고 오면 전체 표시 X
                {
                    TilesReset();
                    return false;
                }

                CellState whatState = _isTower ? CellState.Empty : CellState.Tower;
                _tileMap.ChangeTile(tilePos, cellData.currentState == whatState ? _canSpawnTile : _notSpawnTile);
                _selectCellList.Add(tilePos);//표시가 된다면 이곳에 추가
            }
        }

        return _selectCellList.Count == _towerSize.x * _towerSize.y;
    }//가능 불가능을 타일로 보여주기

    public bool ShowSkillHighlight(Vector2Int _towerPos, MapSkillSO_HTY _skillSO)
    {
        TilesReset();

        for (int x = 0; _skillSO._rangeSize.x > x; x++)
        {
            for (int y = 0; _skillSO._rangeSize.y > y; y++)
            {
                int tileX = (int)Utility_HTY.Instance._pointerPos.x + x - 1;
                int tileY = (int)Utility_HTY.Instance._pointerPos.y + y - 1;
                Vector2Int tilePos = new Vector2Int(tileX, tileY);

                CellData cellData = _tileMap.GetCellData(tilePos);

                if (cellData == null)//정보를 못갖고 오면 전체 표시 X
                {
                    TilesReset();
                    return false;
                }

                CellState whatState = _skillSO._canState==SkillCanUse.Empty1 ? CellState.Empty : _skillSO._canState == SkillCanUse.Unit?CellState.Unit:CellState.NotSpawn;

                if (whatState == CellState.NotSpawn)//상관 없으면 이걸로 표시
                {
                    _tileMap.ChangeTile(tilePos, _canSpawnTile);
                    _selectCellList.Add(tilePos);//표시가 된다면 이곳에 추가
                    return true;
                }
                _tileMap.ChangeTile(tilePos, cellData.currentState == whatState ? _canSpawnTile : _notSpawnTile);
                _selectCellList.Add(tilePos);//표시가 된다면 이곳에 추가
            }
        }

        return _selectCellList.Count == _skillSO._rangeSize.x * _skillSO._rangeSize.y;
    }

    public void TilesReset()
    {
        if (_selectCellList.Count == 0) return;

        _selectCellList.ForEach(cell =>
        {
            _tileMap.ResetTile(cell);
        });
        _selectCellList.Clear();
    }//여러 타일 초기화
}
