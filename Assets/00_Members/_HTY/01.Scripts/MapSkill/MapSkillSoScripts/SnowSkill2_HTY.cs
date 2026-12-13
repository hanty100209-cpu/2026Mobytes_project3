using _00_Members._JJB.Script;
using _00_Members._KTH._02_Scripts.Units;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnowSkill2_HTY : MonoBehaviour
{
    [Header("눈 구름 설정")]
    [SerializeField] private Vector2Int _size = new Vector2Int(2, 2);
    [SerializeField] private float _checkInterval = 0.2f;

    private TileMap_HTY _tileMap;
    private JJBWaveManager _waveManager;
    private Vector2Int _originCell;

    private HashSet<GameObject> _inEnemy = new();
    private HashSet<GameObject> _inUnits = new();

    private void OnEnable()
    {
        _tileMap = TileMap_HTY.Instance;
        _originCell = _tileMap.WorldToCell(transform.position);
        _waveManager = Utility_HTY.Instance._jBaveManager;
        if (_waveManager != null)
            _waveManager.WaveCompleted += HandleWaveCompleted;

        StartCoroutine(CoCheckArea());
    }

    private void HandleWaveCompleted(bool isFinalWave) => DestroySnowCloud();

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

        foreach (var enemyObj in _inEnemy)
        {
            if (enemyObj != null && enemyObj.TryGetComponent(out EnemyFSM enemy))
            {
                enemy.RemoveSlow();
            }
        }

        foreach (var unitObj in _inUnits)
        {
            if (unitObj != null && unitObj.TryGetComponent(out Unit unit) && unit.AttackCompo != null)
            {
                unit.AttackCompo.ResetMapSkillBuff();
            }
        }

        _inEnemy.Clear();
        _inUnits.Clear();
    }

    private IEnumerator CoCheckArea()
    {
        WaitForSeconds wait = new WaitForSeconds(_checkInterval);
        Vector3 minCenter = _tileMap.CellToWord(_originCell);
        Vector3 maxCenter = _tileMap.CellToWord(_originCell + _size - Vector2Int.one);
        Vector3 centerPos = (minCenter + maxCenter) * 0.5f;
        Vector2 boxSize = new Vector2(_size.x * 0.9f, _size.y * 0.9f);

        HashSet<GameObject> currentEnemies = new();
        HashSet<GameObject> currentAllies = new();
        List<GameObject> removeEnemy = new();
        List<GameObject> removeUnits = new();

        while (true)
        {
            yield return wait;

            currentEnemies.Clear();
            currentAllies.Clear();
            removeEnemy.Clear();
            removeUnits.Clear();

            Collider2D[] hits = Physics2D.OverlapBoxAll(centerPos, boxSize, 0f);

            foreach (var hit in hits)
            {
                EnemyFSM enemy = hit.GetComponentInParent<EnemyFSM>();
                if (enemy != null)
                {
                    GameObject enemyObj = enemy.gameObject;
                    currentEnemies.Add(enemyObj);
                    if (!_inEnemy.Contains(enemyObj))
                    {
                        _inEnemy.Add(enemyObj);
                        enemy.ApplySlow(0.1f);
                    }
                }

                Unit unit = hit.GetComponentInParent<Unit>();
                if (unit != null && unit.AttackCompo != null)
                {
                    GameObject unitObj = unit.gameObject;
                    currentAllies.Add(unitObj);
                    if (!_inUnits.Contains(unitObj))
                    {
                        _inUnits.Add(unitObj);
                        unit.AttackCompo.ApplyMapSkillBuff(1.1f, 1f);
                    }
                }
            }

            foreach (var enemyObj in _inEnemy)
            {
                if (enemyObj == null || !currentEnemies.Contains(enemyObj))
                {
                    removeEnemy.Add(enemyObj);
                }
            }

            foreach (var enemyObj in removeEnemy)
            {
                if (enemyObj != null && enemyObj.TryGetComponent(out EnemyFSM enemy))
                {
                    enemy.RemoveSlow();
                }
                _inEnemy.Remove(enemyObj);
            }

            foreach (var unitObj in _inUnits)
            {
                if (unitObj == null || !currentAllies.Contains(unitObj))
                {
                    removeUnits.Add(unitObj);
                }
            }

            foreach (var unitObj in removeUnits)
            {
                if (unitObj != null && unitObj.TryGetComponent(out Unit unit) && unit.AttackCompo != null)
                {
                    unit.AttackCompo.ResetMapSkillBuff();
                }
                _inUnits.Remove(unitObj);
            }
        }
    }

    public void DestroySnowCloud()
    {
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
