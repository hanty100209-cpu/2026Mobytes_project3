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
        _tileMap = TileMap_HTY.Instance;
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

                if (cellData == null)
                {
                    TilesReset();
                    return false;
                }

                CellState whatState = _isTower ? CellState.Empty : CellState.Tower;
                _tileMap.ChangeTile(tilePos, cellData.currentState == whatState ? _canSpawnTile : _notSpawnTile);
                _selectCellList.Add(tilePos);
            }
        }

        return _selectCellList.Count == _towerSize.x * _towerSize.y;
    }

    /*public bool ShowSkillHighlight(Vector2Int skillSize)
    {
        TilesReset();
        for (int x = 0; x < skillSize.x; x++)
        {
            for (int y = 0; y < skillSize.y; y++)
            {
                int tileX = (int)Utility_HTY.Instance._pointerPos.x + x - 1;
                int tileY = (int)Utility_HTY.Instance._pointerPos.y + y - 1;
                Vector2Int tilePos = new Vector2Int(tileX, tileY);

                CellData cellData = _tileMap.GetCellData(tilePos);

                if (cellData == null)
                {
                    TilesReset();
                    return false;
                }
                bool canInstall = (cellData.currentState == CellState.Empty);
                _tileMap.ChangeTile(tilePos, canInstall ? _canSpawnTile : _notSpawnTile);
                _selectCellList.Add(tilePos);
            }
        }

        return _selectCellList.Count == skillSize.x * skillSize.y;
    }*/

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