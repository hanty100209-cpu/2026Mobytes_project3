using _00_Members._JJB.Script;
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
    private JJBWaveManager _waveManager;
    private Vector2Int _originCell;

    private Dictionary<JHY_HealthModule, float> _stayTimers = new();
    private Dictionary<JHY_HealthModule, float> _dotTimers = new();
    private HashSet<JHY_HealthModule> _currentEnemysIn = new();

    private void OnEnable()
    {
        _tileMap = TileMap_HTY.Instance;
        _originCell = _tileMap.WorldToCell(transform.position);
        _waveManager = Utility_HTY.Instance._jBaveManager;
        if (_waveManager != null)
            _waveManager.WaveCompleted += HandleWaveCompleted;

        StartCoroutine(CoCheckArea());
    }

    private void HandleWaveCompleted(bool isFinalWave) => DestroyLake();

    private void OnDisable()
    {
        if (_waveManager != null)
            _waveManager.WaveCompleted -= HandleWaveCompleted;

        StopAllCoroutines();

        // 설치 시 예약한 영역만 반환한다. 타일 이미지와 다른 배치물은 건드리지 않는다.
        if (_tileMap != null)
        {
            foreach (var cell in new RectInt(_originCell, _size).allPositionsWithin)
            {
                var data = _tileMap.GetCellData(cell);
                if (data != null && data.currentState == CellState.SkillTower)
                    data.currentState = CellState.Empty;
            }
        }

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
    }

    private IEnumerator CoCheckArea()
    {
        WaitForSeconds wait = new WaitForSeconds(_checkInterval);
        Vector3 minCenter = _tileMap.CellToWord(_originCell);
        Vector3 maxCenter = _tileMap.CellToWord(_originCell + _size - Vector2Int.one);
        Vector3 centerPos = (minCenter + maxCenter) * 0.5f;
        Vector2 boxSize = new Vector2(_size.x * 0.9f, _size.y * 0.9f);
        List<JHY_HealthModule> removedList = new();

        while (true)
        {
            yield return wait;

            HashSet<JHY_HealthModule> detectFrame = new HashSet<JHY_HealthModule>();
            Collider2D[] hits = Physics2D.OverlapBoxAll(centerPos, boxSize, 0f);

            foreach (var hit in hits)
            {
                var enemy = hit.GetComponentInParent<EnemyFSM>();
                if (enemy == null || !enemy.isActiveAndEnabled) continue;
                var health = enemy.HealthCompo;
                if (health != null && !health.IsDead && detectFrame.Add(health))
                {
                    if (!_stayTimers.ContainsKey(health))
                    {
                        _stayTimers[health] = 0f;
                        _dotTimers[health] = 0f;
                        _currentEnemysIn.Add(health);

                        enemy.ApplySlow(0.2f);
                    }

                    _stayTimers[health] += _checkInterval;
                    if (_stayTimers[health] >= _poisonTriggerTime)
                    {
                        _dotTimers[health] += _checkInterval;
                        if (_dotTimers[health] >= 1f)
                        {
                            _dotTimers[health] = 0f;
                            int dotDamage = Mathf.Max(1, Mathf.RoundToInt(health.MaxHealth * _maxHpPercent));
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
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
