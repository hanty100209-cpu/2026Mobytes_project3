using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class TowerSpawn_HTY : MonoBehaviour, IDragHandler,IPointerDownHandler,IPointerUpHandler
{
    private Vector2Int _towerPos;
    private Vector2Int _currentPos;
    
    public Action<Vector2Int> OnChangePos;
    public Action<TowerSO_HTY> OnSelect;
    public Action<TowerSO_HTY> OffSelect;

    public TowerSO_HTY _currentTower;
    public TowerGhost_HTY ghost_HTY;


    public void OnPointerDown(PointerEventData eventData)
    {
        OnSelect?.Invoke(_currentTower);
    }

    public void OnDrag(PointerEventData eventData)
    {
        _towerPos = new Vector2Int((int)Utility_HTY.Instance._pointerPos.x, (int)Utility_HTY.Instance._pointerPos.y);
        ghost_HTY.transform.position = (Vector3Int)_towerPos;
        _currentPos = _towerPos;
        OnChangePos?.Invoke(_currentPos);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        OffSelect?.Invoke(_currentTower);
        InputSystem.ResetDevice(Pointer.current, true);
    }
}
