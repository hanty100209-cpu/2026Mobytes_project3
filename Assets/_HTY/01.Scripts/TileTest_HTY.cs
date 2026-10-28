using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class TileTest_HTY : MonoBehaviour
{
    
    public class CellData
    {
        public bool Passable;
        public GameObject containedObject;
    }

    private Tilemap _tilemap;
    [SerializeField] private TileBase _tile;
    [SerializeField] private TileBase _outLineTile;
    [SerializeField] private int _width, _height;

    private CellData[,] _boardData;
    private Grid _grid;

    private List<Vector2Int> emptyCellList = new();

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

                if (y == 0 || y == _height - 1 || x == 0 || x == _width - 1)
                {
                    _tilemap.SetTile(new Vector3Int(x, y, 0), _outLineTile);
                    _boardData[x, y].Passable = false;
                }
                else
                {
                    _tilemap.SetTile(new Vector3Int(x, y, 0), _tile);
                    _boardData[x, y].Passable = true;
                    emptyCellList.Add(new Vector2Int(x, y));
                }
            }
        }
    }

    public CellData GetCellData(Vector2Int cellPos)
    {
        if (cellPos.x < 0 || cellPos.x >= _width || cellPos.y < 0 || cellPos.y >= _height)
            return null;
        return _boardData[cellPos.x, cellPos.y];
    }


    public Vector3 CellToWord(Vector2Int cellPos)
    {
        return _grid.GetCellCenterWorld((Vector3Int)cellPos);
    }

    public void ChangeTile(Vector2Int cellPos)
    {
        _tilemap.SetTile((Vector3Int)cellPos, _outLineTile);
        StartCoroutine(ReSetTile(cellPos));
    }

    private IEnumerator ReSetTile(Vector2Int cellPos)
    {
        yield return new WaitForSeconds(2);
        _tilemap.SetTile((Vector3Int)cellPos, _tile);

    }
}
