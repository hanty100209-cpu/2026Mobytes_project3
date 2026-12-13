using _00_Members._JJB.Script;
using _00_Members._KTH._02_Scripts.Units;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ForestTree_HTY : MonoBehaviour
{
    [Header("신목 설정")]
    [SerializeField] private Vector2Int _size = new Vector2Int(2, 2);
    [SerializeField] private float _checkTime = 0.5f;
    [SerializeField] private float _buffMultiplier = 1.15f;

    private TileMap_HTY _tileMap;
    private JJBWaveManager _waveManager;
    private Vector2Int _originCell;
    private List<Vector2Int> _occupyCells = new List<Vector2Int>();
    private List<Vector2Int> _checkCells = new List<Vector2Int>();
    private HashSet<GameObject> _currentUnitsBuff = new HashSet<GameObject>();
    private bool _isDestroyed;

    private void OnEnable()
    {
        _waveManager = Utility_HTY.Instance._jBaveManager;
        if (_waveManager != null)
        {
            _waveManager.WaveCompleted += HandleWaveCleared;
        }
    }

    private void OnDisable()
    {
        if (_waveManager != null)
        {
            _waveManager.WaveCompleted -= HandleWaveCleared;
        }
    }

    private void Start()
    {
        Utility_HTY.Instance.BakeNav();
        _tileMap = TileMap_HTY.Instance;

        _originCell = _tileMap.WorldToCell(transform.position);

        OccupyCells();
        _checkCells = GetCheckCells();
        StartCoroutine(CoCheckUnits());
    }

    private void HandleWaveCleared(bool victory)
    {
        DestroyTree();
    }

    private void OccupyCells()
    {
        _occupyCells.Clear();
        for (int x = 0; x < _size.x; x++)
        {
            for (int y = 0; y < _size.y; y++)
            {
                Vector2Int cellPos = new Vector2Int(_originCell.x + x, _originCell.y + y);
                _occupyCells.Add(cellPos);

                TileMap_HTY.CellData cellData = _tileMap.GetCellData(cellPos);
                if (cellData != null)
                {
                    cellData.currentState = CellState.SkillTower; // 타워 셀
                }
            }
        }
    }

    private IEnumerator CoCheckUnits()
    {
        WaitForSeconds wait = new WaitForSeconds(_checkTime);
        List<GameObject> unitsToRemove = new List<GameObject>();

        while (!_isDestroyed)
        {
            yield return wait;

            HashSet<GameObject> detectFrame = new HashSet<GameObject>();

            foreach (var cellPos in _checkCells)
            {
                Vector3 worldPos = _tileMap.CellToWord(cellPos);
                Collider2D[] hits = Physics2D.OverlapBoxAll(worldPos, new Vector2(0.95f, 0.95f), 0f);

                foreach (var hit in hits)
                {
                    Unit unit = hit.GetComponentInParent<Unit>();
                    if (unit != null)
                    {
                        GameObject unitObj = unit.gameObject;
                        detectFrame.Add(unitObj);

                        if (!_currentUnitsBuff.Contains(unitObj))
                        {
                            _currentUnitsBuff.Add(unitObj);
                            unit.AttackCompo.SetTreeSpeedMultiplier(_buffMultiplier);
                            Debug.Log($"{unitObj.name}에게 {_buffMultiplier}배 버프 적용");
                        }
                    }
                }
            }

            unitsToRemove.Clear();
            foreach (var unitObj in _currentUnitsBuff)
            {
                if (unitObj == null)
                {
                    unitsToRemove.Add(unitObj);
                }
                else if (!detectFrame.Contains(unitObj))
                {
                    if (unitObj.TryGetComponent(out Unit unit))
                    {
                        unit.AttackCompo.SetTreeSpeedMultiplier(1f);
                        Debug.Log($"{unitObj.name} 버프 해제");
                    }
                    unitsToRemove.Add(unitObj);
                }
            }

            foreach (var unitObj in unitsToRemove)
            {
                _currentUnitsBuff.Remove(unitObj);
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
                bool isIn = (x >= _originCell.x && x < _originCell.x + _size.x && y >= _originCell.y && y < _originCell.y + _size.y);
                if (!isIn) cells.Add(new Vector2Int(x, y));
            }
        }
        return cells;
    }

    public void DestroyTree()
    {
        if (_isDestroyed) return;
        _isDestroyed = true;

        foreach (var unitObj in _currentUnitsBuff)
        {
            if (unitObj != null && unitObj.TryGetComponent(out Unit unit))
            {
                unit.AttackCompo.SetTreeSpeedMultiplier(1f);
                Debug.Log($"{unitObj.name} 버프 해제");
            }
        }

        _currentUnitsBuff.Clear();
        foreach (var cellPos in _occupyCells)
        {
            var cellData = _tileMap.GetCellData(cellPos);
            if (cellData?.currentState == CellState.SkillTower) cellData.currentState = CellState.Empty;
            _tileMap.ResetTile(cellPos);
        }
        _occupyCells.Clear();
        Destroy(gameObject);
    }
}
