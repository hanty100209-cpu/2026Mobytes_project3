using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using static TileMap_HTY;

public class UnitChangeWall_HTY : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    private Vector2 _unitPos;//리백용
    private Vector2Int _unitTilePos;//리백용

    private Vector2Int _unitPosTileChange;
    private TileHighlights_HTY _highlighter;


    public void GetPosAndRange(Vector3 pos)
    {
        _unitPos = new Vector2(pos.x + 0.5f, pos.y + 0.5f); 
        _unitTilePos = new Vector2Int((int)pos.x, (int)pos.y);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.position = Utility_HTY.Instance._pointerPos;
        _highlighter.ShowUnitChangeWall(_unitTilePos, new Vector2Int(2, 2));
        foreach (var cell in _highlighter._selectCellList)
            TileMap_HTY.Instance.GetCellData(cell).currentState = CellState.Tower;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Utility_HTY.Instance._pointerPos;
        _unitPosTileChange = new Vector2Int((int)transform.position.x,(int)transform.position.y);
        _highlighter.ShowUnitChangeWall(_unitPosTileChange, new Vector2Int(2,2));
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Debug.Log("변경완");
        transform.position = _unitPos;

        foreach (var cell in _highlighter._selectCellList)
            TileMap_HTY.Instance.GetCellData(cell).currentState = CellState.Unit;

    }
}
