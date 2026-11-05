using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;


public class TileMap_HTY : MonoBehaviour
{
    public enum CellState
    {
        Empty,
        Tower,
        Unit,
        NotSpawn
    }

    public class CellData
    {
        public CellState currentState;
        public TileBase tileBase;
    }

    [Header("TileMapSetting")]
    [SerializeField] private TileBase _tile;
    [SerializeField] private TileBase _outLineTile;
    [SerializeField] private int _width, _height;
    [Header("TileMapCopy")]
    [SerializeField] private Tilemap _wantTileMap;
    [SerializeField] private TileBase[] _useTiles;


    private Tilemap _tilemap;
    private Grid _grid;
    private CellData[,] _boardData;
    



    private void Awake()
    {
        _grid = GetComponent<Grid>();
        _tilemap = GetComponentInChildren<Tilemap>();
        _boardData = new CellData[_width, _height];
    }

    private void Start()
    {
        CreateTile();
    }

    private void CreateTile()
    {
        for (int y = 0; y < _height; y++)
        {
            for (int x = 0; x < _width; x++)
            {
                _boardData[x, y] = new CellData();
                if (_wantTileMap != null)
                {
                    foreach (var tile in _useTiles)//타일맵 생성용
                    {
                        if (_wantTileMap.GetTile(new Vector3Int(x, y, 0)) == tile)
                        {
                            _tilemap.SetTile(new Vector3Int(x, y, 0), tile);

                            _boardData[x, y].currentState = CellState.Empty;
                            _boardData[x, y].tileBase = tile;
                        }
                    }
                }
                else
                {
                    if (y == 0 || y == _height - 1 || x == 0 || x == _width - 1)//일일이 생성용
                    {
                        _tilemap.SetTile(new Vector3Int(x, y, 0), _outLineTile);
                        _boardData[x, y].currentState = CellState.NotSpawn;
                        _boardData[x, y].tileBase = _outLineTile;

                    }
                    else
                    {
                        _tilemap.SetTile(new Vector3Int(x, y, 0), _tile);
                        _boardData[x, y].currentState = CellState.Empty;
                        _boardData[x, y].tileBase = _tile;
                    }
                }
            }
        }
    }//기본 타일 맵 만들기

    public CellData GetCellData(Vector2Int cellPos)//타일 데이터를 반환
    {
        if (cellPos.x < 0 || cellPos.x >= _width || cellPos.y < 0 || cellPos.y >= _height)
            return null;
        return _boardData[cellPos.x, cellPos.y];
    }

    public Vector3 CellToWord(Vector2Int cellPos)//타일 자표를 월드 좌표로 반환
    {
        return _grid.GetCellCenterWorld((Vector3Int)cellPos);
    }

    public void ChangeTile(Vector2Int cellPos,TileBase tileBase)//타일 바꾸기
    {
        if(cellPos.x <0||cellPos.y < 0)
        {
            return;
        }
        _tilemap.SetTile((Vector3Int)cellPos, tileBase);
    }

    public void ResetTile(Vector2Int cellPos)//원상복구
    {
        _tilemap.SetTile((Vector3Int)cellPos, GetCellData(cellPos).tileBase);
    }
}
