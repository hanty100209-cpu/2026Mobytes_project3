using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

using static TileMap_HTY;

public class TileHighlights_HTY : MonoBehaviour
{
    [SerializeField] private TileBase _canSpawnTile;
    [SerializeField] private TileBase _notSpawnTile;
    [SerializeField] private Tilemap itemPreview;
    [SerializeField] private TileBase itemPreviewTile;
    private Vector2Int? itemPreviewOrigin;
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
                if (!Utility_HTY.Instance.GetCanGo() && !_isUnit)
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

    public bool ShowUnitBuff(Vector2Int _unitPos, Vector2Int _unitSize)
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
                _tileMap.ChangeTile(tilePos, cellData.currentState == CellState.Unit? _canSpawnTile : _notSpawnTile);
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

                _tileMap.ChangeTile(tilePos, cellData.currentState == CellState.Tower || cellData.currentState == CellState.Unit ? _canSpawnTile : _notSpawnTile);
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

    public void ShowItemHighlight(Vector2Int origin)
    {
        if (itemPreview == null || itemPreviewTile == null || itemPreviewOrigin == origin)
            return;

        ClearItemHighlight();
        if (!_tileMap.Has2X2Area(origin))
            return;

        Vector3Int cell = (Vector3Int)origin;
        itemPreview.SetTile(cell, itemPreviewTile);
        itemPreview.SetTile(cell + Vector3Int.right, itemPreviewTile);
        itemPreview.SetTile(cell + Vector3Int.up, itemPreviewTile);
        itemPreview.SetTile(cell + Vector3Int.right + Vector3Int.up, itemPreviewTile);
        itemPreviewOrigin = origin;
    }

    public void ShowMineHighlight(Vector2Int position, bool canPlace)
    {
        if (itemPreview == null || itemPreviewTile == null)
            return;

        Vector3Int cell = (Vector3Int)position;
        if (itemPreviewOrigin != position)
        {
            ClearItemHighlight();
            itemPreview.SetTile(cell, itemPreviewTile);
            itemPreview.SetTileFlags(cell, itemPreview.GetTileFlags(cell) & ~TileFlags.LockColor);
            itemPreviewOrigin = position;
        }

        itemPreview.SetColor(cell, canPlace
            ? new Color(0.35f, 1f, 0.45f, 0.8f)
            : new Color(1f, 0.28f, 0.35f, 0.8f));
    }

    public void ClearItemHighlight()
    {
        if (!itemPreviewOrigin.HasValue)
            return;

        itemPreview.ClearAllTiles();
        itemPreviewOrigin = null;
    }
}