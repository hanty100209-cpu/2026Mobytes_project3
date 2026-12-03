using _00_Members._KTH._02_Scripts.Units;
using System.Collections.Generic;
using UnityEngine;

public class SnowSkill2_HTY : MonoBehaviour
{
    [Header("눈 구름 설정")]
    [SerializeField] private Vector2Int _size = new Vector2Int(2, 2);
    [SerializeField] private float _checkInterval = 0.2f;

    private TileMap_HTY _tileMap;
    private Vector2Int _originCell;
    private List<Vector2Int> _occupyCells = new List<Vector2Int>();

    private HashSet<GameObject> _inEnemy = new();
    private HashSet<GameObject> _inUntis = new();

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

    private IEnumerator<WaitForSeconds> CoCheckArea()
    {
        WaitForSeconds wait = new WaitForSeconds(_checkInterval);
        Vector3 centerPos = transform.position + new Vector3(_size.x * 0.5f - 0.5f, _size.y * 0.5f - 0.5f, 0f);
        Vector2 boxSize = new Vector2(_size.x * 0.9f, _size.y * 0.9f);

        while (true)
        {
            yield return wait;

            HashSet<GameObject> currentEnemies = new();
            HashSet<GameObject> currentAllies = new();

            Collider2D[] hits = Physics2D.OverlapBoxAll(centerPos, boxSize, 0f);

            foreach (var hit in hits)
            {
                if (hit.TryGetComponent(out EnemyFSM enemy))
                {
                    GameObject enemyObj = enemy.gameObject;
                    currentEnemies.Add(enemyObj);
                    if (!_inEnemy.Contains(enemyObj))
                    {
                        _inEnemy.Add(enemyObj);
                        //enemy.ApplySlow(0.1f); // 이속 감소
                    }
                }
                 if (hit.TryGetComponent(out Unit unit))
                {
                    GameObject unitObj = unit.gameObject;
                    currentAllies.Add(unitObj);
                    if (!_inUntis.Contains(unitObj))
                    {
                        _inUntis.Add(unitObj);
                        //unit.ApplyDamageBuff(0.1f); // 데미w 증가
                    }
                }
            }

            HashSet<GameObject> removeEnemy = new();

            foreach (var enemyObj in _inEnemy)
                removeEnemy.Add(enemyObj);


            foreach (var enemyObj in removeEnemy)
            {
                //enemyObj.GetComponent<EnemyFSM>().RemoveSlow(_slowRate);
                _inEnemy.Remove(enemyObj);
            }
        }
    }

    public void DestroySnowCloud()
    {
        _inEnemy.Clear();
        _inUntis.Clear();
        _occupyCells.Clear();
        Destroy(gameObject);
    }
}