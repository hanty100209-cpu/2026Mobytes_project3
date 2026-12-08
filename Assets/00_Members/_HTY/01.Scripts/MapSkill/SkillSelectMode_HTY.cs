using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using _00_Members._Tutorial;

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
    private UnitAttackBase _hoveredUnit; // 드래그 중 현재 가리키고 있는 유닛

    public void OnSelectMode(MapSkillSO_HTY skillSo)
    {
        _currentSkill = skillSo;

        // 1. 즉시 발동형 (CheckUse)
        if (skillSo._useType == SkillUseType.CheckUse)
        {
            UseSkill(skillSo);
            TutorialEvents.RaiseMapSkillUsed(skillSo);
            return;
        }

        // 2. 드래그 & 드롭 선택 모드 진입 (Spawn, Unit 공통)
        IsSelecting = true;

        _setActiveObj.ForEach(obj => obj.SetActive(false));
        _filter?.SetActive(true);

        if (skillSo._useType == SkillUseType.Spawn && _towerGhost != null)
        {
            if (skillSo._spawnPrefab != null && skillSo._spawnPrefab.TryGetComponent(out SpriteRenderer sr))
            {
                _towerGhost.ChangeImage(sr.sprite);
            }
            _towerGhost.ShowGhost();
        }
    }

    private void Update()
    {
        if (!IsSelecting || _currentSkill == null) return;

        var pointer = Pointer.current;
        if (pointer == null) return;

        // UI 위에서 드래그를 시작하는 경우 무시
        if (pointer.press.wasPressedThisFrame && IsPointerOverUI()) return;

        // 1. 드래그 시작 및 진행 중
        if (pointer.press.wasPressedThisFrame || (pointer.press.isPressed && _isDragging))
        {
            _isDragging = true;
            Vector2 worldPos = GetWorldPosition();

            if (_currentSkill._useType == SkillUseType.Spawn)
            {
                UpdateSpawnDrag(worldPos);
            }
            else if (_currentSkill._useType == SkillUseType.Unit)
            {
                UpdateUnitDrag(worldPos);
            }
        }
        // 2. 드롭 (손을 뗐을 때)
        else if (pointer.press.wasReleasedThisFrame && _isDragging)
        {
            _isDragging = false;

            // UI 위에서 손을 뗐다면 취소 처리 (친구 코드의 DroppedOnUI와 동일)
            if (!IsPointerOverUI())
            {
                Vector2 worldPos = GetWorldPosition();

                if (_currentSkill._useType == SkillUseType.Spawn)
                {
                    TrySpawn();
                }
                else if (_currentSkill._useType == SkillUseType.Unit)
                {
                    TryApplyUnitBuff(worldPos);
                }
            }

            OffSelectMode();
        }
    }

    // --- [Spawn] 드래그 & 드롭 처리 ---
    private void UpdateSpawnDrag(Vector2 worldPos)
    {
        Vector2Int gridPos = new Vector2Int(Mathf.RoundToInt(worldPos.x), Mathf.RoundToInt(worldPos.y));

        if (_towerGhost != null)
            _towerGhost.transform.position = _tileMap.CellToWord(gridPos);

        _highlighter?.ShowTowerHighlight(gridPos, _currentSkill._spawnSize, true);
    }

    private void TrySpawn()
    {
        if (_highlighter == null || _highlighter._selectCellList.Count == 0) return;

        foreach (var cellPos in _highlighter._selectCellList)
        {
            var cellData = _tileMap.GetCellData(cellPos);
            if (cellData == null || cellData.currentState != CellState.Empty)
            {
                Debug.Log("설치 불가 구역입니다.");
                return;
            }
        }

        Vector2Int targetCell = _highlighter._selectCellList[0];
        Vector3 spawnWorldPos = _tileMap.CellToWord(targetCell);

        if (_currentSkill._spawnPrefab != null)
        {
            Instantiate(_currentSkill._spawnPrefab, spawnWorldPos, Quaternion.identity);
            TutorialEvents.RaiseMapSkillUsed(_currentSkill);
            foreach (var cellPos in _highlighter._selectCellList)
            {
                var cellData = _tileMap.GetCellData(cellPos);
                if (cellData != null)
                    cellData.currentState = CellState.Tower;
            }
        }
    }

    // --- [Unit] 드래그 & 드롭 처리 ---
    private void UpdateUnitDrag(Vector2 worldPos)
    {
        // 드래그하는 동안 마우스/손가락 아래의 유닛을 실시간으로 체크
        UnitAttackBase currentHover = FindUnitAt(worldPos);

        if (_hoveredUnit != currentHover)
        {
            _hoveredUnit = currentHover;

            // (선택 사항) 드래그 중 유닛 위에 올라갔을 때 타일 하이라이트나 이펙트 표시가 필요하다면 여기에 추가
            // 예: if (_hoveredUnit != null) _highlighter?.ShowTowerHighlight(...);
        }
    }

    private void TryApplyUnitBuff(Vector2 worldPos)
    {
        // 드롭 순간의 위치에서 친구 코드(DragItem.FindUnitAt)와 동일한 방식으로 유닛 탐색
        UnitAttackBase targetAttack = FindUnitAt(worldPos);

        if (targetAttack != null)
        {
            TutorialEvents.RaiseMapSkillUsed(_currentSkill);
            // targetAttack.ApplyAttacksMapBuff(_currentSkill._attackDamage);
            // targetAttack.ApplySpeedMapBuff(_currentSkill._attackSpeed);
            Debug.Log($"{targetAttack.name}에게 드롭하여 버프 적용 완료!");
        }
        else
        {
            Debug.Log("드롭 위치에 유닛이 없어 취소되었습니다.");
        }
    }

    private void UseSkill(MapSkillSO_HTY skillSo)
    {
        if (skillSo._isFireBall)
        {
            // fireball 실행
        }
        else
        {
            // firefield 실행
        }
    }

    public void OffSelectMode()
    {
        IsSelecting = false;
        _currentSkill = null;
        _isDragging = false;
        _hoveredUnit = null;

        _setActiveObj.ForEach(obj => obj.SetActive(true));
        _filter?.SetActive(false);
        _towerGhost?.HideGhost();
        _highlighter?.TilesReset();
    }

    // --- 친구 코드(DragItem)와 동일한 유틸리티 메서드 ---
    private UnitAttackBase FindUnitAt(Vector2 position)
    {
        foreach (var attack in UnitAttackBase.ActiveUnits)
        {
            var renderer = attack.Owner?.RendererCompo;
            if (renderer == null) continue;

            foreach (var sprite in renderer.GetComponentsInChildren<SpriteRenderer>())
            {
                if (!sprite.enabled || sprite.sprite == null) continue;
                var bounds = sprite.bounds;
                if (bounds.Contains(new Vector3(position.x, position.y, bounds.center.z)))
                    return attack;
            }
        }
        return null;
    }

    private Vector2 GetWorldPosition()
    {
        if (Camera.main != null && Pointer.current != null)
            return Camera.main.ScreenToWorldPoint(Pointer.current.position.ReadValue());
        return Vector2.zero;
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
