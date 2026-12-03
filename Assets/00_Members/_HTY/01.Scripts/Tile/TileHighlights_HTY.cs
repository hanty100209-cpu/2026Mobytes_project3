using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

using static TileMap_HTY;

public class TileHighlights_HTY : MonoBehaviour
{
    [SerializeField] private TileBase _canSpawnTile;
    [SerializeField] private TileBase _notSpawnTile;
    public CheckTileGo_HTY _checkTile;
    private TileMap_HTY _tileMap;

    public List<Vector2Int> _selectCellList { get; private set; } = new();

    private void Awake()
    {
        _tileMap = TileMap_HTY.Instance;
    }

    public bool ShowTowerHighlight(Vector2Int _unitPos, Vector2Int _unitSize, bool _isUnit)
    {
        TilesReset();
        for (int x = 0; _unitSize.x > x; x++)
        {
            for (int y = 0; _unitSize.y > y; y++)
            {
                int tileX = _unitPos.x + x - 1;
                int tileY = _unitPos.y + y - 1;
                Vector2Int tilePos = new Vector2Int(tileX, tileY);

                CellData cellData = _tileMap.GetCellData(tilePos);

                if (cellData == null)
                {
                    TilesReset();
                    return false;
                }
                
                CellState whatState = !_isUnit ? CellState.Empty : CellState.Tower;
                _tileMap.ChangeTile(tilePos, cellData.currentState == whatState ? _canSpawnTile : _notSpawnTile);
                if (!_checkTile._canGo && !_isUnit)
                {
                    _tileMap.ChangeTile(tilePos,_notSpawnTile);
                    _selectCellList.Add(tilePos);
                    return false;
                }
                _selectCellList.Add(tilePos);


            }
        }

        return _selectCellList.Count == _unitSize.x * _unitSize.y;
    }

    public bool ShowUnitChangeWall(Vector2Int _unitPos,Vector2Int _unitSize)
    {
        TilesReset();
        for (int x = 0; _unitSize.x > x; x++)
        {
            for (int y = 0; _unitSize.y > y; y++)
            {
                int tileX = _unitPos.x + x - 1;
                int tileY = _unitPos.y + y - 1;
                Vector2Int tilePos = new Vector2Int(tileX, tileY);

                CellData cellData = _tileMap.GetCellData(tilePos);

                if (cellData == null)
                {
                    TilesReset();
                    return false;
                }

                CellState whatState = CellState.Tower;
                _tileMap.ChangeTile(tilePos, cellData.currentState == whatState ? _canSpawnTile : _notSpawnTile);
                _selectCellList.Add(tilePos);


            }
        }

        return _selectCellList.Count == _unitSize.x * _unitSize.y;
    }


    public void TilesReset()
    {
        if (_selectCellList.Count == 0) return;

        _selectCellList.ForEach(cell =>
        {
            _tileMap.ResetTile(cell);
        });
        _selectCellList.Clear();
    }
}