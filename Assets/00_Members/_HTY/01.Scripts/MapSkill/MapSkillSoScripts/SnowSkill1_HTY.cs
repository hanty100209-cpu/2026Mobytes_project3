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
    private List<Vector2Int> _occupyCells = new List<Vector2Int>();

    private HashSet<GameObject> _currentIn = new();
    private bool _isDestroyed;

    private void OnEnable()
    {
        if (Utility_HTY.Instance != null && Utility_HTY.Instance._jBaveManager != null)
        {
            _waveManager = Utility_HTY.Instance._jBaveManager;
            _waveManager.OnWaveCleared += HandleWaveCleared;
        }
    }

    private void OnDisable()
    {
        if (_waveManager != null)
        {
            _waveManager.OnWaveCleared -= HandleWaveCleared;
        }
    }

    private void Start()
    {
        _tileMap = TileMap_HTY.Instance;
        _originCell = _tileMap.WorldToCell(transform.position);

        RegisCells();
        StartCoroutine(CoCheckArea());
    }

    private void HandleWaveCleared(int stageNum, int waveNum)
    {
        DestroyIce();
    }

    private void RegisCells()
    {
        _occupyCells.Clear();
        for (int x = 0; x < _size.x; x++)
        {
            for (int y = 0; y < _size.y; y++)
            {
                _occupyCells.Add(new Vector2Int(_originCell.x + x, _originCell.y + y));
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

        HashSet<GameObject> detectFrame = new();
        List<GameObject> removeEnemy = new();

        while (!_isDestroyed)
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
        if (_isDestroyed) return;
        _isDestroyed = true;

        foreach (var enemyObj in _currentIn)
        {
            if (enemyObj != null && enemyObj.TryGetComponent(out EnemyFSM enemy))
            {
                enemy.RemoveSlow();
            }
        }

        _currentIn.Clear();

        foreach (var cellPos in _occupyCells)
        {
            _tileMap.ResetTile(cellPos);
        }
        _occupyCells.Clear();
        Destroy(gameObject);
    }
}
