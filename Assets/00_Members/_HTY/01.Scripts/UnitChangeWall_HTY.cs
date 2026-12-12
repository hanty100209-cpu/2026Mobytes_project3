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

    public Vector2Int TilePos => _unitTilePos;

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
        SpawnManager_HTY.Instance.SetSpawnObj(false);
        TouchCameraScroll_HTY.isExternallyLocked = true;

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
        SpawnManager_HTY.Instance.SetSpawnObj(true);
        TouchCameraScroll_HTY.isExternallyLocked = false;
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
            else if (TrySwapTarget(out UnitChangeWall_HTY targetUnit))
            {
                SwapUnit(targetUnit);
            }
            else
            {
                RestoreOriginalPosition();
            }
        }
        else
        {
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

    private bool TrySwapTarget(out UnitChangeWall_HTY targetUnit)
    {
        targetUnit = null;

        if (_highlighter._selectCellList.Count != 4)
            return false;

        foreach (var cell in _highlighter._selectCellList)
        {
            if (TileMap_HTY.Instance.GetCellData(cell) == null)
                return false;
        }

        Vector2 dropSnapPos = new Vector2(_unitPosTileChange.x, _unitPosTileChange.y);

        UnitChangeWall_HTY[] allUnits = FindObjectsByType<UnitChangeWall_HTY>(FindObjectsSortMode.None);
        foreach (var unit in allUnits)
        {
            if (unit == this || unit._isDrag) continue;
            Vector2 targetPos = new Vector2(unit._unitPos.x, unit._unitPos.y);
            if (Vector2.Distance(dropSnapPos, targetPos) < 0.2f)
            {
                targetUnit = unit;
                return true;
            }
        }

        return false;
    }

    private void SwapUnit(UnitChangeWall_HTY targetUnit)
    {
        _highlighter.ShowUnitChangeWall(_unitTilePos, new Vector2Int(2, 2));
        foreach (var cell in _highlighter._selectCellList)
        {
            var cellData = TileMap_HTY.Instance.GetCellData(cell);
            if (cellData != null)
            {
                cellData.currentState = CellState.Unit;
            }
        }

        targetUnit.MoveToPosition(_unitPos, _unitTilePos);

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
