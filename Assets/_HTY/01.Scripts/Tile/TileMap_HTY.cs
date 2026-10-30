using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileMap_HTY : MonoBehaviour
{
    public class CellData
    {
        public bool CanSpawn;
        public GameObject containedObject;
        public TileBase tileBase;
    }


    [Header("TileMapSetting")]
    [SerializeField] private TileBase _tile;
    [SerializeField] private TileBase _outLineTile;
    [SerializeField] private TileBase _canSpawnTile;
    [SerializeField] private TileBase _notSpawnTile;
    [SerializeField] private int _width, _height;

    [SerializeField] private Tilemap _wantTileMap;
    [SerializeField] private TileBase[] _tiles;


    private Tilemap _tilemap;
    private Grid _grid;
    private CellData[,] _boardData;

    //private List<Vector2Int> _emptyCellList = new();
    private List<Vector2Int> _currentCellList = new();
    [SerializeField] private TowerSpawner_HTY _towerSpawner;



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


                foreach (var tile in _tiles)
                {
                    if (_wantTileMap.GetTile(new Vector3Int(x, y, 0)) == tile)
                    {
                        _tilemap.SetTile(new Vector3Int(x, y, 0), tile);

                        _boardData[x, y].CanSpawn = tile == _tile;
                        _boardData[x, y].tileBase = tile;
                    }
                }
                /*if (y == 0 || y == _height - 1 || x == 0 || x == _width - 1)
                {
                    _tilemap.SetTile(new Vector3Int(x, y, 0), _outLineTile);
                    _boardData[x, y].CanSpawn = false;
                    _boardData[x, y].tileBase=_outLineTile;

                }
                else
                {
                    _tilemap.SetTile(new Vector3Int(x, y, 0), _tile);
                    _boardData[x, y].CanSpawn = true;
                    _boardData[x, y].tileBase = _tile;
                }*/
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

    private void ResetTile(Vector2Int cellPos)//원상복구
    {
        _tilemap.SetTile((Vector3Int)cellPos, GetCellData(cellPos).tileBase);
    }

    public void ShowSelectCell(Vector2Int _towerPos,Vector2Int _towerSize)
    {
        ShowTileReset();
        _currentCellList.Clear();
        for (int i = 0; _towerSize.x > i; i++)
        {
            for (int j = 0; _towerSize.y > j; j++)
            {
                int tileX = (int)Utility_HTY.Instance._pointerPos.x + i - 1;
                int tileY = (int)Utility_HTY.Instance._pointerPos.y + j - 1;
                Vector2Int tilePos = new Vector2Int(tileX,tileY);
                
                var cellData = GetCellData(tilePos);

                if (cellData == null)
                {
                    ShowTileReset();
                    _currentCellList.Clear();
                    return;
                }

                ChangeTile(tilePos, cellData.CanSpawn ? _canSpawnTile : _notSpawnTile);

                _currentCellList.Add(tilePos);
            }
        }
    }//가능 불가능을 타일로 보여주기

    public void ShowTileReset()
    {
        foreach(var tile in _currentCellList)
        {
            ResetTile(tile);
        }
    }//여러 타일 초기화

    public bool CheckRange()
    {
        if (_currentCellList.Count == 0)
            return false;

        foreach (var cell in _currentCellList)
        {
            if (!GetCellData(cell).CanSpawn)
                return false;
        }

        return true;
    }//현재 범위에서 설치 가능여부 확인

    public void SelectEnd()
    {
        if (CheckRange())
        {
            SpawnTower();
        }
        ShowTileReset();
        _currentCellList.Clear();
    }//선택 끝내기(드롭 단계)

    public void SpawnTower()
    {
        foreach (var tile in _currentCellList)
        {
            GetCellData(tile).CanSpawn = false;
        }
    }//타워가 설치될 때 설치 상태변환
}
