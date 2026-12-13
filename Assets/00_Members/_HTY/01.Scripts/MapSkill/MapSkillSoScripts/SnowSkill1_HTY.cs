using _00_Members._JJB.Script;
using _JHY.Scripts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnowSkill1_HTY : MonoBehaviour
{
    [Header("빙판 길 설정")]
    [SerializeField] private Vector2Int _size = new Vector2Int(2, 3);
    [SerializeField] private float _slowRate = 0.2f;
    [SerializeField] private float _checkInterval = 0.2f;

    private TileMap_HTY _tileMap;
    private JJBWaveManager _waveManager;
    private Vector2Int _originCell;

    private HashSet<GameObject> _currentIn = new();

    private void OnEnable()
    {
        _tileMap = TileMap_HTY.Instance;
        _originCell = _tileMap.WorldToCell(transform.position);
        _waveManager = Utility_HTY.Instance._jBaveManager;
        if (_waveManager != null)
            _waveManager.WaveCompleted += HandleWaveCompleted;

        StartCoroutine(CoCheckArea());
    }

    private void HandleWaveCompleted(bool isFinalWave) => DestroyIce();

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

        foreach (var enemyObj in _currentIn)
        {
            if (enemyObj != null && enemyObj.TryGetComponent(out EnemyFSM enemy))
            {
                enemy.RemoveSlow();
            }
        }

        _currentIn.Clear();
    }

    private IEnumerator CoCheckArea()
    {
        WaitForSeconds wait = new WaitForSeconds(_checkInterval);
        Vector3 minCenter = _tileMap.CellToWord(_originCell);
        Vector3 maxCenter = _tileMap.CellToWord(_originCell + _size - Vector2Int.one);
        Vector3 centerPos = (minCenter + maxCenter) * 0.5f;
        Vector2 boxSize = new Vector2(_size.x * 0.9f, _size.y * 0.9f);

        HashSet<GameObject> detectFrame = new();
        List<GameObject> removeEnemy = new();

        while (true)
        {
            yield return wait;

            detectFrame.Clear();
            removeEnemy.Clear();

            Collider2D[] hits = Physics2D.OverlapBoxAll(centerPos, boxSize, 0f);

            foreach (var hit in hits)
            {
                JHY_HealthModule enemyHealth = hit.GetComponentInParent<JHY_HealthModule>();
                if (enemyHealth != null)
                {
                    if (enemyHealth.IsDead) continue;

                    GameObject enemyObj = enemyHealth.gameObject;
                    detectFrame.Add(enemyObj);

                    if (!_currentIn.Contains(enemyObj))
                    {
                        _currentIn.Add(enemyObj);
                        if (enemyObj.TryGetComponent(out EnemyFSM enemy))
                        {
                            enemy.ApplySlow(_slowRate);
                        }
                    }
                }
            }

            foreach (var enemyObj in _currentIn)
            {
                if (enemyObj == null || !detectFrame.Contains(enemyObj))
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
                _currentIn.Remove(enemyObj);
            }
        }
    }

    public void DestroyIce()
    {
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
