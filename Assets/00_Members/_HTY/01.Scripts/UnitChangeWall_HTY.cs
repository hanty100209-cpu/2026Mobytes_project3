using _00_Members._KTH._02_Scripts.UI;
using _00_Members._KTH._02_Scripts.Units;
using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using UnityEngine;
using UnityEngine.EventSystems;
using static TileMap_HTY;

public class UnitChangeWall_HTY : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    private Transform _unitRoot;
    private UnitAttackBase _attack;
    private Vector3 _unitPos; // 리백용
    private Vector2Int _unitTilePos; // 리백용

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

        if (!forceCancel && CanSpawn())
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
        else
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

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.dragging || eventData.button != PointerEventData.InputButton.Left) return;

        if (transform.root.TryGetComponent(out Unit unit))
            UnitBuffInfoUI.Instance.Show(unit);
    }
}
