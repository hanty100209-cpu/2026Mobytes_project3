using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SkillSelectMode_HTY : MonoBehaviour
{
    [Header("UI & Filter")]
    public List<GameObject> _setActiveObj;
    public GameObject _filter;

    [Header("References")]
    [SerializeField] private TileHighlights_HTY _highlighter;
    [SerializeField] private TowerGhost_HTY _towerGhost;
    [SerializeField] private TileMap_HTY _tileMap;

    private MapSkillSO_HTY _currentSkill;
    public bool IsSelecting { get; private set; } = false;
    private bool _isDragging = false;

    public void OnSelectMode(MapSkillSO_HTY skillSo)
    {
        _currentSkill = skillSo;
        IsSelecting = true;

        _setActiveObj.ForEach(obj => obj.SetActive(false));
        if (_filter != null) _filter.SetActive(true);

        switch (skillSo._useType)
        {
            case SkillUseType.Spawn:
                if (_towerGhost != null)
                {
                    if (skillSo._spawnPrefab != null && skillSo._spawnPrefab.TryGetComponent<SpriteRenderer>(out var sr))
                    {
                        _towerGhost.ChangeImage(sr.sprite);
                    }

                    _towerGhost.ShowGhost();
                }
                break;
            case SkillUseType.CheckUse:
                ExecuteInstantSkill(skillSo);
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
            HandleTouchSpawnInput();
        }
    }

    private void HandleTouchSpawnInput()
    {
        var pointer = Pointer.current;
        if (pointer == null) return;
        if (pointer.press.wasPressedThisFrame || (pointer.press.isPressed && _isDragging))
        {
            _isDragging = true;
            UpdateSkillGhostAndHighlight();
        }
        else if (pointer.press.wasReleasedThisFrame && _isDragging)
        {
            _isDragging = false;
            TryConfirmSpawn();
        }
    }

    private void UpdateSkillGhostAndHighlight()
    {
        Vector2 pointerPos = Utility_HTY.Instance._pointerPos;
        Vector2Int gridPos = new Vector2Int(Mathf.RoundToInt(pointerPos.x), Mathf.RoundToInt(pointerPos.y));
        if (_towerGhost != null)
        {
            _towerGhost.transform.position = _tileMap.CellToWord(gridPos);
        }
        Vector2Int skillSize = new Vector2Int(2, 2);
        _highlighter.ShowTowerHighlight(gridPos, skillSize, true);
    }

    private void TryConfirmSpawn()
    {
        if (_highlighter._selectCellList.Count > 0)
        {
            Vector2Int targetCell = _highlighter._selectCellList[0];
            Vector3 spawnWorldPos = _tileMap.CellToWord(targetCell);

            if (_currentSkill._spawnPrefab != null)
            {
                Instantiate(_currentSkill._spawnPrefab, new Vector2(spawnWorldPos.x +0.5f, spawnWorldPos.y + 0.5f), Quaternion.identity);
            }
        }

        OffSelectMode();
    }

    private void ExecuteInstantSkill(MapSkillSO_HTY skillSo)
    {
        OffSelectMode();
    }

    public void OffSelectMode()
    {
        IsSelecting = false;
        _currentSkill = null;
        _isDragging = false;

        _setActiveObj.ForEach(obj => obj.SetActive(true));
        if (_filter != null) _filter.SetActive(false);

        if (_towerGhost != null)
        {
            _towerGhost.HideGhost();
        }

        if (_highlighter != null)
        {
            _highlighter.TilesReset();
        }
    }
}