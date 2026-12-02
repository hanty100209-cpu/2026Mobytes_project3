using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using _00_Members._KTH._02_Scripts.Units;

public class SkillSelectMode_HTY : MonoBehaviour
{
    [Header("오브젝트")]
    public List<GameObject> _setActiveObj;
    public GameObject _filter;

    [Header("필요 기능")]
    [SerializeField] private TileHighlights_HTY _highlighter;
    [SerializeField] private TowerGhost_HTY _towerGhost;
    [SerializeField] private TileMap_HTY _tileMap;

    private MapSkillSO_HTY _currentSkill;
    public bool IsSelecting { get; private set; } = false;
    private bool _isDragging = false;


    public void OnSelectMode(MapSkillSO_HTY skillSo)
    {
        _currentSkill = skillSo;

        if (skillSo._useType == SkillUseType.CheckUse)//쓰면 끝인 애
        {
            UseSkill(skillSo);
            return;
        }

        IsSelecting = true;

        _setActiveObj.ForEach(obj => obj.SetActive(false));
        _filter?.SetActive(true);

        switch (skillSo._useType)
        {
            case SkillUseType.Spawn:
                if (_towerGhost != null)
                {
                    if (skillSo._spawnPrefab.TryGetComponent(out SpriteRenderer sr))
                    {
                        _towerGhost.ChangeImage(sr.sprite);
                    }
                    _towerGhost.ShowGhost();
                }
                break;

            case SkillUseType.Unit:
                break;
        }
    }

    private void Update()
    {
        if (!IsSelecting || _currentSkill == null) return;

        if (_currentSkill._useType == SkillUseType.Spawn)
        {
            SpawnInput();
        }
        else if (_currentSkill._useType == SkillUseType.Unit)
        {
            UnitInput();
        }
    }

    private void SpawnInput()
    {
        var pointer = Pointer.current;
        if (pointer == null) return;

        if (pointer.press.wasPressedThisFrame || (pointer.press.isPressed && _isDragging))
        {
            _isDragging = true;
            GhostAndHighlight();
        }
        else if (pointer.press.wasReleasedThisFrame && _isDragging)
        {
            _isDragging = false;
            TrySpawn();
        }
    }

    private void GhostAndHighlight()
    {
        Vector2 pointerPos = Utility_HTY.Instance._pointerPos;
        Vector2Int gridPos = new Vector2Int(Mathf.RoundToInt(pointerPos.x), Mathf.RoundToInt(pointerPos.y));

        if (_towerGhost != null)
            _towerGhost.transform.position = _tileMap.CellToWord(gridPos);
        
        _highlighter.ShowTowerHighlight(gridPos, _currentSkill._spawnSize, true);
    }

    private void TrySpawn()
    {
        if (_highlighter._selectCellList.Count > 0)
        {
            bool canspawn = true;
            foreach (var cellPos in _highlighter._selectCellList)
            {
                var cellData = _tileMap.GetCellData(cellPos);
                if (cellData == null || cellData.currentState != CellState.Empty)
                {
                    canspawn = false;
                    break;
                }
            }

            if (canspawn)
            {
                Vector2Int targetCell = _highlighter._selectCellList[0];
                Vector3 spawnWorldPos = _tileMap.CellToWord(targetCell);

                if (_currentSkill._spawnPrefab != null)
                {
                    Instantiate(_currentSkill._spawnPrefab, spawnWorldPos, Quaternion.identity);
                    foreach (var cellPos in _highlighter._selectCellList)
                    {
                        var cellData = _tileMap.GetCellData(cellPos);
                        if (cellData != null)
                        {
                            cellData.currentState = CellState.Tower;
                        }
                    }
                }
            }
            else
            {
                Debug.Log("not spawn");
            }
        }

        OffSelectMode();
    }

    private void UnitInput()
    {
        var pointer = Pointer.current;
        if (pointer == null) return;

        if (pointer.press.wasPressedThisFrame)
        {
            Vector2 worldPos = Utility_HTY.Instance._pointerPos;
            Collider2D hit = Physics2D.OverlapPoint(worldPos);

            if (hit != null && hit.TryGetComponent(out Unit targetUnit))
            {
                //targetUnit.AttackCompo.ApplyAttacksMapBuff(_currentSkill._attackDamage);
                //targetUnit.AttackCompo.ApplySpeedMapBuff(_currentSkill._attackSpeed);
                OffSelectMode();
            }
            else
            {
                Debug.Log("선택된 유닛 없으 ㅁ");
            }
        }
    }

    private void UseSkill(MapSkillSO_HTY skillSo)
    {
        if (skillSo._isFireBall)
        {
            //fireball실행
        }
        else
        {
            //firefied
        }
    }

    public void OffSelectMode()
    {
        IsSelecting = false;
        _currentSkill = null;
        _isDragging = false;

        _setActiveObj.ForEach(obj => obj.SetActive(true));
        _filter?.SetActive(false);
        _towerGhost?.HideGhost();
        _highlighter?.TilesReset();
    }
}