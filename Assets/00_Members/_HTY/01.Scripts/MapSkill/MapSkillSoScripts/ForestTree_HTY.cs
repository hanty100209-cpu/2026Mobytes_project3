using _00_Members._KTH._02_Scripts.Units;
using System.Collections.Generic;
using UnityEngine;

public class ForestTree_HTY : MonoBehaviour
{
    [Header("신목 설정")]
    [SerializeField] private Vector2Int _size = new Vector2Int(2, 2);
    [SerializeField] private float _checkTiem = 0.5f;

    private TileMap_HTY _tileMap;
    private Vector2Int _originCell;
    private List<Vector2Int> _OccupyCells = new List<Vector2Int>();
    private HashSet<GameObject> _currentUnitsBuff = new HashSet<GameObject>();

    private void Start()
    {
        _tileMap = TileMap_HTY.Instance;
        Grid grid = _tileMap.GetComponent<Grid>();

        Vector3Int cellInt = grid.WorldToCell(transform.position);
        _originCell = new Vector2Int(cellInt.x + TileMap_HTY._offsetX, cellInt.y + TileMap_HTY._offsetY);

        OccupyCells();
        StartCoroutine(CoCheckUnits());
    }

    private void OccupyCells()
    {
        _OccupyCells.Clear();
        for (int x = 0; x < _size.x; x++)
        {
            for (int y = 0; y < _size.y; y++)
            {
                Vector2Int cellPos = new Vector2Int(_originCell.x + x, _originCell.y + y);
                _OccupyCells.Add(cellPos);

                TileMap_HTY.CellData cellData = _tileMap.GetCellData(cellPos);
                if (cellData != null)
                {
                    cellData.currentState = CellState.Tower;//타워 셀
                }
            }
        }
    }

    private IEnumerator<WaitForSeconds> CoCheckUnits()
    {
        WaitForSeconds wait = new WaitForSeconds(_checkTiem);
        List<Vector2Int> checkCells = GetCheckCells();

        while (true)
        {
            yield return wait;

            HashSet<GameObject> detectFrame = new HashSet<GameObject>();

            foreach (var cellPos in checkCells)
            {
                Vector3 worldPos = _tileMap.CellToWord(cellPos);
                Collider2D[] hits = Physics2D.OverlapBoxAll(worldPos, new Vector2(0.98f, 0.98f), 0f);

                foreach (var hit in hits)
                {
                    if (hit.TryGetComponent(out Unit unit))
                    {
                        GameObject unitObj = unit.gameObject;
                        detectFrame.Add(unitObj);
                        if (!_currentUnitsBuff.Contains(unitObj))//중복은 X
                        {
                            _currentUnitsBuff.Add(unitObj);
                            //unit.ApplySpeedBuff(0.15f);//여기에 버프 넣기
                        }
                    }
                }
            }
        }
    }

    private List<Vector2Int> GetCheckCells()
    {
        List<Vector2Int> cells = new();
        int minX = _originCell.x - 1;
        int maxX = _originCell.x + _size.x;
        int minY = _originCell.y - 1;
        int maxY = _originCell.y + _size.y;

        for (int x = minX; x <= maxX; x++)
        {
            for (int y = minY; y <= maxY; y++)
            {
                bool isIn = (x >= _originCell.x && x < _originCell.x + _size.x &&y >= _originCell.y && y < _originCell.y + _size.y);
                if (!isIn) cells.Add(new Vector2Int(x, y));
            }
        }
        return cells;
    }

    public void DestroyTree()
    {
        foreach (var unitObj in _currentUnitsBuff)
        {
            if (unitObj != null && unitObj.TryGetComponent(out Unit unit))
            {
                // unit.RemoveSpeedBuff(_buffAmount); //버프 제거
            }
        }

        _currentUnitsBuff.Clear();
        foreach (var cellPos in _OccupyCells)
        {
            var cellData = _tileMap.GetCellData(cellPos);
            if (cellData != null) cellData.currentState = CellState.Empty;
            _tileMap.ResetTile(cellPos);
        }
        _OccupyCells.Clear();
        Destroy(gameObject);
    }
}