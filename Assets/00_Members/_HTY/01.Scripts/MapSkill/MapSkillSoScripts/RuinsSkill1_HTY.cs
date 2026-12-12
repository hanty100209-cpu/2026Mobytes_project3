using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using _JHY.Scripts;

public class RuinsSkill1_HTY : MonoBehaviour//ai사용 컴포 =-> 범위 도트데미지 구현 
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
    private bool _isDestroyed;

    private void Start()
    {
        _tileMap = TileMap_HTY.Instance;
        _originCell = _tileMap.WorldToCell(transform.position);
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
                    cellData.currentState = CellState.Tower;
                }
            }
        }
    }

    private IEnumerator CoCheckArea()
    {
        WaitForSeconds wait = new WaitForSeconds(_checkInterval);
        Vector3 minCenter = _tileMap.CellToWord(_originCell);
        Vector3 maxCenter = _tileMap.CellToWord(_originCell + _size - Vector2Int.one);
        Vector3 centerPos = (minCenter + maxCenter) * 0.5f;
        Vector2 boxSize = new Vector2(_size.x * 0.9f, _size.y * 0.9f);
        List<JHY_HealthModule> removedList = new();

        while (!_isDestroyed)
        {
            yield return wait;

            HashSet<JHY_HealthModule> detectFrame = new HashSet<JHY_HealthModule>();
            Collider2D[] hits = Physics2D.OverlapBoxAll(centerPos, boxSize, 0f);

            foreach (var hit in hits)
            {
                JHY_HealthModule health = hit.GetComponentInParent<JHY_HealthModule>();
                if (health != null)
                {
                    if (health.IsDead) continue;
                    detectFrame.Add(health);

                    if (!_stayTimers.ContainsKey(health))
                    {
                        _stayTimers[health] = 0f;
                        _dotTimers[health] = 0f;
                        _currentEnemysIn.Add(health);

                        EnemyFSM enemy = health.GetComponentInParent<EnemyFSM>();
                        if (enemy != null) enemy.ApplySlow(0.2f);
                    }

                    _stayTimers[health] += _checkInterval;
                    if (_stayTimers[health] >= _poisonTriggerTime)
                    {
                        _dotTimers[health] += _checkInterval;
                        if (_dotTimers[health] >= 1f)
                        {
                            _dotTimers[health] = 0f;
                            int dotDamage = Mathf.Max(1, Mathf.RoundToInt(health.Health * _maxHpPercent));
                            MapSkillVfx_KBG.Hit(health.transform.position, true);
                            health.GetDamage(gameObject, dotDamage);
                        }
                    }
                }
            }

            removedList.Clear();
            foreach (var health in _currentEnemysIn)
            {
                if (health == null || health.IsDead || !detectFrame.Contains(health))
                {
                    removedList.Add(health);
                }
            }

            foreach (var health in removedList)
            {
                if (health != null)
                {
                    EnemyFSM enemy = health.GetComponentInParent<EnemyFSM>();
                    if (enemy != null) enemy.RemoveSlow();
                }
                _stayTimers.Remove(health);
                _dotTimers.Remove(health);
                _currentEnemysIn.Remove(health);
            }
        }
    }

    public void DestroyLake()
    {
        if (_isDestroyed) return;
        _isDestroyed = true;

        foreach (var health in _currentEnemysIn)
        {
            if (health != null)
            {
                EnemyFSM enemy = health.GetComponentInParent<EnemyFSM>();
                if (enemy != null) enemy.RemoveSlow();
            }
        }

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
