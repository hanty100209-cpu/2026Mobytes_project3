using _KTH._02_Scripts.Loading;
using _00_Members._KTH._02_Scripts.ShopItems.Items;
using System.Collections.Generic;
using NavMeshPlus.Components;
using UnityEngine;
using UnityEngine.Tilemaps;
using _KTH._02_Scripts.CoreLib;

public enum CellState
{
    Empty,
    Tower,
    Unit,
    NotSpawn,
    SkillTower
}

public class TileMap_HTY : MonoSingleton<TileMap_HTY>
{
    public class CellData
    {
        public CellState currentState;
        public TileBase tileBase;
        public PlacedMine mine;
    }

    [Header("TileMapSetting")]
    [SerializeField] private TileBase _tile;
    [SerializeField] private TileBase _outLineTile;
    [SerializeField] private int _width, _height;
    public static int _offsetX, _offsetY;
    public static readonly RectInt BattleBounds = new RectInt(-7, -23, 14, 48);
    [Header("TileMapCopy")]
    [field: SerializeField] public Tilemap _wantTileMap { get; private set; }
    [field: SerializeField] public Tilemap _wantTileTree { get; private set; }
    [SerializeField] private HashSet<TileBase> _useTiles = new();
    [SerializeField] private NavMeshSurface surface;
    [SerializeField] private Vector2Int mapOffset = new(0, 3);
    private Vector3Int GetSourceCell(int x, int y) => new Vector3Int(x - mapOffset.x, y - mapOffset.y, 0);
    [Header("TileCanSpawn")]
    [SerializeField] private Tilemap _notSpawnTile;
    [SerializeField] private TileBase _canSpawn;
    [SerializeField] private TileBase _notSpawn;


    public Tilemap _tileMapTemplate;
    private Grid _grid;
    private CellData[,] _boardData;

    private Tilemap tileMap;

    private int count;

    public void Init(StageData data)
    {
        _grid = GetComponent<Grid>();
        _boardData = new CellData[_width, _height];
        _notSpawnTile = data.notSpawnTile.GetComponentInChildren<Tilemap>();

        _offsetX = _width / 2;
        _offsetY = _height / 2;

        _wantTileMap = data.stage[0].GetComponentInChildren<Tilemap>();
        BoundsInt bounds = _wantTileMap.cellBounds;

        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            if (_wantTileMap.HasTile(pos))
            {
                _useTiles.Add(_wantTileMap.GetTile(pos));
            }
        }

        CreateTile();
        if ((data.stageNum < 1 || data.stageNum > 4) && data.stage.Length > 1 && data.stage[1] != null)
        {
            _wantTileTree = data.stage[1].GetComponentInChildren<Tilemap>();
            if (_wantTileTree != null) SpawnTree();
        }

        if (data.navBoundyPrefab != null)
        {
            Instantiate(data.navBoundyPrefab, new Vector3(-19f, 67f, 0f), Quaternion.identity);
        }

        Physics2D.SyncTransforms();
        Utility_HTY.Instance.BakeNav();
    }

    private void SpawnTree()
    {
        Tilemap treeMap = Instantiate(_tileMapTemplate, transform);
        treeMap.GetComponent<TilemapRenderer>().sortingOrder = count++;

        for (int y = 0; y < _height; y++)
        {
            for (int x = 0; x < _width; x++)
            {
                var sourceCell = GetSourceCell(x, y);
                if (!BattleBounds.Contains(new Vector2Int(x - _offsetX, y - _offsetY))) continue;
                var tile = _wantTileTree.GetTile(sourceCell);
                if (tile != null)
                {
                    var destPos = GetOffsetPos(new Vector2(x, y));
                    treeMap.SetTile(destPos, tile);
                    treeMap.SetTransformMatrix(destPos, _wantTileTree.GetTransformMatrix(sourceCell));
                }
            }
        }
    }

    private void CreateTile()
    {
        tileMap = Instantiate(_tileMapTemplate, transform);
        tileMap.gameObject.GetComponent<TilemapRenderer>().sortingOrder = count;
        count++;
        for (int y = 0; y < _height; y++)
        {
            for (int x = 0; x < _width; x++)
            {
                _boardData[x, y] = new CellData();
                if (!BattleBounds.Contains(new Vector2Int(x - _offsetX, y - _offsetY)))
                {
                    _boardData[x, y].currentState = CellState.NotSpawn;
                    continue;
                }
                if (_wantTileMap != null)
                {
                    var sourceCell = GetSourceCell(x, y);
                    foreach (var tile in _useTiles)//타일맵 생성용
                    {
                        if (_wantTileMap.GetTile(sourceCell) == tile)
                        {
                            CopyTileVisual(sourceCell, GetOffsetPos(new Vector2(x, y)), tile);

                            if (_notSpawnTile != null && _notSpawnTile.GetTile(sourceCell) == _notSpawn)
                            {
                                _boardData[x, y].currentState = CellState.NotSpawn;
                            }
                            else
                            {
                                _boardData[x, y].currentState = CellState.Empty;
                            }

                            _boardData[x, y].tileBase = tile;
                        }
                    }
                }
                else
                {
                    if (y == 0 || y == _height - 1 || x == 0 || x == _width - 1)//일일이 생성용
                    {
                        tileMap.SetTile(GetOffsetPos(new Vector2(x, y)), _outLineTile);
                        _boardData[x, y].currentState = CellState.NotSpawn;
                        _boardData[x, y].tileBase = _outLineTile;

                    }
                    else
                    {
                        tileMap.SetTile(GetOffsetPos(new Vector2(x, y)), _tile);
                        _boardData[x, y].currentState = CellState.Empty;
                        _boardData[x, y].tileBase = _tile;
                    }
                }
            }
        }
    }//기본 타일 맵 만들기

    public Vector2Int WorldToCell(Vector2 worldPos)
    {
        return (Vector2Int)_grid.WorldToCell(worldPos);
    }

    public bool Has2X2Area(Vector2Int cell)
    {
        return _boardData != null
               && GetCellData(cell) != null
               && GetCellData(cell + Vector2Int.right) != null
               && GetCellData(cell + Vector2Int.up) != null
               && GetCellData(cell + Vector2Int.one) != null;
    }

    public CellData GetCellData(Vector2Int cellPos)//타일 데이터를 반환
    {
        if (cellPos.x + _offsetX < 0 || cellPos.x + _offsetX >= _width || cellPos.y + _offsetY < 0 || cellPos.y + _offsetY >= _height)
            return null;
        return _boardData[cellPos.x + _offsetX, cellPos.y + _offsetY];
    }

    public Vector3 CellToWord(Vector2Int cellPos)//타일 자표를 월드 좌표로 반환
    {
        return _grid.GetCellCenterWorld((Vector3Int)cellPos);
    }

    public void ChangeTile(Vector2Int cellPos, TileBase tileBase)//타일 바꾸기
    {
        if (cellPos.x + _offsetX < 0 || cellPos.y + _offsetY < 0)
        {
            return;
        }
        tileMap.SetTile((Vector3Int)cellPos, tileBase);
    }

    public void ResetTile(Vector2Int cellPos)//원상복구
    {
        var position = (Vector3Int)cellPos;
        var tile = GetCellData(cellPos).tileBase;
        if (_wantTileMap == null || tile == null)
        {
            tileMap.SetTile(position, tile);
            return;
        }

        var source = GetSourceCell(cellPos.x + _offsetX, cellPos.y + _offsetY);
        CopyTileVisual(source, position, tile);
    }

    private void CopyTileVisual(Vector3Int source, Vector3Int destination, TileBase tile)
    {
        var change = new TileChangeData(destination, tile, _wantTileMap.GetColor(source),
            _wantTileMap.GetTransformMatrix(source));
        tileMap.SetTile(change, ignoreLockFlags: true);
    }

    public Vector3Int GetOffsetPos(Vector2 pos)
    {
        return new Vector3Int((int)pos.x - _offsetX, (int)pos.y - _offsetY, 0);
    }
}
