using System.Collections.Generic;
using UnityEngine;
using _JHY.Scripts;

public class RuinsSkill1_HTY : MonoBehaviour//ai 사용 컴포넌트//도트딜 시스템 구현의 구조를 위해 사용
{
    [Header("오염호수 설정")]
    [SerializeField] private Vector2Int _size = new Vector2Int(3, 2);
    [SerializeField] private float _checkInterval = 0.2f;
    [SerializeField] private float _poisonTriggerTime = 8f;
    [SerializeField] private float _maxHpPercent = 0.02f;

    private TileMap_HTY _tileMap;
    private Vector2Int _originCell;
    private List<Vector2Int> _occupyCells = new List<Vector2Int>();

    private Dictionary<JHY_HealthModule, float> _stayTimers = new();
    private Dictionary<JHY_HealthModule, float> _dotTimers = new();
    private HashSet<JHY_HealthModule> _currentEnemysIn = new();

    private void Start()
    {
        _tileMap = TileMap_HTY.Instance;
        Grid grid = _tileMap.GetComponent<Grid>();
        Vector3Int cellInt = grid.WorldToCell(transform.position);
        _originCell = new Vector2Int(cellInt.x + TileMap_HTY._offsetX, cellInt.y + TileMap_HTY._offsetY);
        OccupyCells();
        StartCoroutine(CoCheckArea());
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

                var cellData = _tileMap.GetCellData(cellPos);
                if (cellData != null)
                {
                    cellData.currentState = CellState.Tower; //타워 샐
                }
            }
        }
    }

    private IEnumerator<WaitForSeconds> CoCheckArea()
    {
        WaitForSeconds wait = new WaitForSeconds(_checkInterval);
        Vector3 centerPos = transform.position + new Vector3(_size.x * 0.5f - 0.5f, _size.y * 0.5f - 0.5f, 0f);
        Vector2 boxSize = new Vector2(_size.x * 0.9f, _size.y * 0.9f);

        while (true)
        {
            yield return wait;

            HashSet<JHY_HealthModule> detectFrame = new HashSet<JHY_HealthModule>();
            Collider2D[] hits = Physics2D.OverlapBoxAll(centerPos, boxSize, 0f);

            foreach (var hit in hits)
            {
                if (hit.TryGetComponent(out JHY_HealthModule health))
                {
                    if (health.IsDead) continue;
                    detectFrame.Add(health);

                    if (!_stayTimers.ContainsKey(health))
                    {
                        _stayTimers[health] = 0f;
                        _dotTimers[health] = 0f;
                        _currentEnemysIn.Add(health);
                        //if (hit.TryGetComponent(out EnemyFSM enemy)) enemy.ApplySlow(0.2f);
                    }

                    _stayTimers[health] += _checkInterval;
                    if (_stayTimers[health] >= _poisonTriggerTime)
                    {
                        _dotTimers[health] += _checkInterval;
                        if (_dotTimers[health] >= 1f) // 1초 주기
                        {
                            _dotTimers[health] = 0f;
                            int dotDamage = Mathf.Max(1, Mathf.RoundToInt(health.Health * _maxHpPercent));
                            health.GetDamage(gameObject, dotDamage);
                        }
                    }
                }
            }

            HashSet<JHY_HealthModule> removedList = new();
            foreach (var health in _currentEnemysIn) removedList.Add(health);

            foreach (var health in removedList)
            {
                if (health != null)
                {
                    //if (health.TryGetComponent(out EnemyFSM enemy)) enemy.RemoveSlow(0.2f);
                }
                _stayTimers.Remove(health);
                _dotTimers.Remove(health);
                _currentEnemysIn.Remove(health);
            }
        }
    }

    public void DestroyLake()
    {
        //foreach (var health in _currentEnemysIn) if (health != null && health.TryGetComponent(out EnemyFSM enemy)) enemy.RemoveSlow(0.2f);

        _stayTimers.Clear();
        _dotTimers.Clear();
        _currentEnemysIn.Clear();

        foreach (var cellPos in _occupyCells)
        {
            var cellData = _tileMap.GetCellData(cellPos);
            if (cellData != null) cellData.currentState = CellState.Empty;
            _tileMap.ResetTile(cellPos);
        }

        _occupyCells.Clear();
        Destroy(gameObject);
    }
}