using _00_Members._KTH._02_Scripts.UI;
using _00_Members._KTH._02_Scripts.Units;
using UnityEngine;
using UnityEngine.EventSystems;
using static TileMap_HTY;

public class UnitChangeWall_HTY : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    private Vector2 _unitPos; // 리백용
    private Vector2Int _unitTilePos; // 리백용

    private Vector2Int _unitPosTileChange;
    private Vector2Int _lastHighlightPos;
    private TileHighlights_HTY _highlighter;
    private SpawnManager_HTY placementHud;

    private bool _isDrag = false;

    public void InitData(Vector3 pos, TileHighlights_HTY high)
    {
        _highlighter = high;
        _unitPos = new Vector2(pos.x + 0.5f, pos.y + 0.5f);
        _unitTilePos = new Vector2Int(Mathf.FloorToInt(pos.x) + 1, Mathf.FloorToInt(pos.y) + 1);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (_isDrag || eventData.button != PointerEventData.InputButton.Left) return;

        _isDrag = true;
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
        if (!_isDrag) return;

        transform.position = Utility_HTY.Instance._pointerPos;

        _unitPosTileChange = new Vector2Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.y)
        );

        if (_unitPosTileChange != _lastHighlightPos)
        {
            _lastHighlightPos = _unitPosTileChange;
            _highlighter.ShowUnitChangeWall(_unitPosTileChange, new Vector2Int(2, 2));
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!_isDrag) return;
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

            _unitPos = new Vector2(_unitPosTileChange.x, _unitPosTileChange.y);
            _unitTilePos = _unitPosTileChange;
            transform.position = _unitPos;
        }
        else
        {
            transform.position = _unitPos;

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
        if (eventData.button != PointerEventData.InputButton.Left) return;

        if (transform.root.TryGetComponent(out Unit unit))
            UnitBuffInfoUI.Instance.Show(unit);
    }
}
