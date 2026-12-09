using _00_Members._KTH._02_Scripts.UI;
using _00_Members._KTH._02_Scripts.Units;
using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using UnityEngine;
using UnityEngine.EventSystems;
using static TileMap_HTY;

public class UnitChangeWall_HTY : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler//ai 사용 -> 유닛 to 유닛 만들떄 사용
{
    private Transform _unitRoot;
    private UnitAttackBase _attack;
    private Vector3 _unitPos; // 원래 위치 복구(롤백)용 월드 좌표
    private Vector2Int _unitTilePos; // 원래 위치 복구용 타일 기준 좌표

    private Vector2Int _unitPosTileChange;
    private Vector2Int _lastHighlightPos;
    private TileHighlights_HTY _highlighter;
    private SpawnManager_HTY placementHud;
    private Camera _dragCamera;
    private Vector2 _grabOffset;
    private int _dragPointerId;

    private bool _isDrag = false;

    public void InitData(Vector3 pos, TileHighlights_HTY high)
    {
        _dragCamera = Camera.main;
        _highlighter = high;
        _unitRoot = transform.root;
        if (_unitRoot.TryGetComponent(out Unit unit)) _attack = unit.AttackCompo;
        _unitPos = _unitRoot.position;
        _unitTilePos = new Vector2Int(Mathf.FloorToInt(pos.x) + 1, Mathf.FloorToInt(pos.y) + 1);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (_isDrag || eventData.button != PointerEventData.InputButton.Left) return;

        _dragCamera = eventData.pressEventCamera;
        if (_dragCamera == null) return;

        Vector2 pressPoint = _dragCamera.ScreenToWorldPoint(eventData.pressPosition);
        _grabOffset = (Vector2)_unitRoot.position - pressPoint;
        _dragPointerId = eventData.pointerId;
        _isDrag = true;
        if (_attack != null) _attack.IsPlacementDragging = true;
        placementHud = FindAnyObjectByType<SpawnManager_HTY>();
        placementHud?.SetPlacementDrag(this, true);
        _unitPosTileChange = _unitTilePos;
        _lastHighlightPos = _unitTilePos;

        // 드래그 시작 시 내가 원래 차지하고 있던 4칸을 빈 타워 상태(Tower)로 임시 해제
        _highlighter.ShowUnitChangeWall(_unitTilePos, new Vector2Int(2, 2));
        foreach (var cell in _highlighter._selectCellList)
        {
            var cellData = TileMap_HTY.Instance.GetCellData(cell);
            if (cellData != null)
            {
                cellData.currentState = CellState.Tower;
            }
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!_isDrag || eventData.pointerId != _dragPointerId || _dragCamera == null) return;

        Vector2 dragPoint = _dragCamera.ScreenToWorldPoint(eventData.position);
        Vector2 position = dragPoint + _grabOffset;
        _unitRoot.position = new Vector3(position.x, position.y, _unitPos.z);

        _unitPosTileChange = new Vector2Int(
            Mathf.RoundToInt(position.x),
            Mathf.RoundToInt(position.y)
        );

        if (_unitPosTileChange != _lastHighlightPos)
        {
            _lastHighlightPos = _unitPosTileChange;
            _highlighter.ShowUnitChangeWall(_unitPosTileChange, new Vector2Int(2, 2));
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!_isDrag || eventData.pointerId != _dragPointerId) return;
        EndDragUnit();
    }

    private void OnDisable()
    {
        if (_isDrag) EndDragUnit(forceCancel: true);
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && _isDrag) EndDragUnit(forceCancel: true);
    }

    public void EndDragUnit(bool forceCancel = false)
    {
        if (!_isDrag) return;

        if (placementHud != null)
            placementHud.SetPlacementDrag(this, false);
        placementHud = null;

        if (!forceCancel)
        {
            // 1순위: 빈 공간(4칸 모두 Tower)인지 확인 후 일반 이동
            if (CanSpawn())
            {
                foreach (var cell in _highlighter._selectCellList)
                {
                    var cellData = TileMap_HTY.Instance.GetCellData(cell);
                    if (cellData != null)
                    {
                        cellData.currentState = CellState.Unit;
                    }
                }

                _unitPos = new Vector3(_unitPosTileChange.x, _unitPosTileChange.y, _unitPos.z);
                _unitTilePos = _unitPosTileChange;
                _unitRoot.position = _unitPos;
            }
            // 2순위: 4칸 모두 다른 단일 유닛이 차지하고 있는지 확인 후 위치 교환(스왑)
            else if (TryFindSwapTarget(out UnitChangeWall_HTY targetUnit))
            {
                SwapWithUnit(targetUnit);
            }
            // 3순위: 이동 불가 영역이면 원래 위치로 복구
            else
            {
                RestoreOriginalPosition();
            }
        }
        else
        {
            // 강제 취소 시 원래 위치로 복구
            RestoreOriginalPosition();
        }

        _isDrag = false;
        if (_attack != null) _attack.IsPlacementDragging = false;
        _highlighter?.TilesReset();
    }

    private bool CanSpawn()
    {
        if (_highlighter._selectCellList.Count != 4)
            return false;

        foreach (var cell in _highlighter._selectCellList)
        {
            var cellData = TileMap_HTY.Instance.GetCellData(cell);
            if (cellData == null || cellData.currentState != CellState.Tower)
            {
                return false;
            }
        }
        return true;
    }

    private bool TryFindSwapTarget(out UnitChangeWall_HTY targetUnit)
    {
        targetUnit = null;

        // 1. 선택된 셀이 4칸이고 모두 유효한 타일(맵 범위 내)인지 확인
        if (_highlighter._selectCellList.Count != 4)
            return false;

        foreach (var cell in _highlighter._selectCellList)
        {
            if (TileMap_HTY.Instance.GetCellData(cell) == null)
                return false;
        }

        // 2. 내가 드롭하려는 스냅 기준 월드 좌표 계산
        Vector2 dropSnapPos = new Vector2(_unitPosTileChange.x, _unitPosTileChange.y);

        // 3. 씬에 배치된 모든 유닛을 순회하며 위치가 정확히 일치하는 유닛 탐색
        UnitChangeWall_HTY[] allUnits = FindObjectsByType<UnitChangeWall_HTY>(FindObjectsSortMode.None);
        foreach (var unit in allUnits)
        {
            // 자기 자신과 현재 드래그 중인 유닛은 제외
            if (unit == this || unit._isDrag) continue;

            // 상대 유닛의 현재 월드 위치(_unitPos)와 내 드롭 위치가 오차 0.2 이내로 일치하면
            // 2x2 영역 4칸 전체가 동일한 유닛의 자리임을 의미함
            Vector2 targetPos = new Vector2(unit._unitPos.x, unit._unitPos.y);
            if (Vector2.Distance(dropSnapPos, targetPos) < 0.2f)
            {
                targetUnit = unit;
                return true;
            }
        }

        return false;
    }

    private void SwapWithUnit(UnitChangeWall_HTY targetUnit)
    {
        // 1. 내가 드래그를 시작하면서 비워두었던 원래 4칸을 다시 Unit 상태로 복구
        // (이제 이 4칸은 상대 유닛이 차지하게 됨)
        _highlighter.ShowUnitChangeWall(_unitTilePos, new Vector2Int(2, 2));
        foreach (var cell in _highlighter._selectCellList)
        {
            var cellData = TileMap_HTY.Instance.GetCellData(cell);
            if (cellData != null)
            {
                cellData.currentState = CellState.Unit;
            }
        }

        // 2. 상대 유닛을 내 원래 위치(_unitPos, _unitTilePos)로 이동
        targetUnit.MoveToPosition(_unitPos, _unitTilePos);

        // 3. 내 유닛을 드롭한 위치(_unitPosTileChange)로 이동
        // (상대 유닛이 있던 4칸의 타일 상태도 Unit으로 확실하게 갱신)
        _highlighter.ShowUnitChangeWall(_unitPosTileChange, new Vector2Int(2, 2));
        foreach (var cell in _highlighter._selectCellList)
        {
            var cellData = TileMap_HTY.Instance.GetCellData(cell);
            if (cellData != null)
            {
                cellData.currentState = CellState.Unit;
            }
        }

        _unitPos = new Vector3(_unitPosTileChange.x, _unitPosTileChange.y, _unitPos.z);
        _unitTilePos = _unitPosTileChange;
        _unitRoot.position = _unitPos;
    }

    public void MoveToPosition(Vector3 newWorldPos, Vector2Int newTilePos)
    {
        _unitPos = new Vector3(newWorldPos.x, newWorldPos.y, _unitPos.z);
        _unitTilePos = newTilePos;
        _unitRoot.position = _unitPos;
    }

    private void RestoreOriginalPosition()
    {
        _unitRoot.position = _unitPos;

        _highlighter.ShowUnitChangeWall(_unitTilePos, new Vector2Int(2, 2));
        foreach (var cell in _highlighter._selectCellList)
        {
            var cellData = TileMap_HTY.Instance.GetCellData(cell);
            if (cellData != null)
            {
                cellData.currentState = CellState.Unit;
            }
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.dragging || eventData.button != PointerEventData.InputButton.Left) return;

        if (transform.root.TryGetComponent(out Unit unit))
            UnitBuffInfoUI.Instance.Show(unit);
    }
}
