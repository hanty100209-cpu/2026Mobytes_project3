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
    private Vector2Int _originCell;
    private List<Vector2Int> _occupyCells = new List<Vector2Int>();

    private HashSet<GameObject> _currentIn = new();

    private void Start()
    {
        _tileMap = TileMap_HTY.Instance;


        Grid grid = _tileMap.GetComponent<Grid>();
        Vector3Int cellInt = grid.WorldToCell(transform.position);
        _originCell = new Vector2Int(cellInt.x + TileMap_HTY._offsetX, cellInt.y + TileMap_HTY._offsetY);

        RegisCells();
        StartCoroutine(CoCheckArea());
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
        Vector3 centerPos = transform.position + new Vector3(_size.x * 0.5f - 0.5f, _size.y * 0.5f - 0.5f, 0f);
        Vector2 boxSize = new Vector2(_size.x * 0.9f, _size.y * 0.9f);

        HashSet<GameObject> detectFrame=new();

        while (true)
        {
            yield return wait;

            detectFrame.Clear();

            Collider2D[] hits = Physics2D.OverlapBoxAll(centerPos, boxSize, 0f);

            foreach (var hit in hits)
            {
                if (hit.TryGetComponent(out _JHY.Scripts.JHY_HealthModule enemyHealth))
                {
                    GameObject enemyObj = enemyHealth.gameObject;
                    detectFrame.Add(enemyObj);

                    if (!_currentIn.Contains(enemyObj))
                    {
                        _currentIn.Add(enemyObj);
                        //enemyObj.GetComponent<EnemyFSM>().ApplySlow(_slowRate);
                    }
                }
            }

            HashSet<GameObject> removeEnemy = new();

            foreach (var enemyObj in _currentIn)
                removeEnemy.Add(enemyObj);
            

            foreach (var enemyObj in removeEnemy)
            {
                //enemyObj.GetComponent<EnemyFSM>().RemoveSlow(_slowRate);
                _currentIn.Remove(enemyObj);
            }
        }
    }

    public void DestroyIce()
    {
        foreach (var enemyObj in _currentIn)
        {
            if (enemyObj != null && enemyObj.TryGetComponent(out EnemyFSM enemy))
            {
                //enemyObj.GetComponent<EnemyFSM>().RemoveSlow(_slowRate);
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