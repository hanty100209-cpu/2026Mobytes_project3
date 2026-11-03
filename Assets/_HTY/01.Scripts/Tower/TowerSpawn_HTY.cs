using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class TowerSpawn_HTY : MonoBehaviour, IDragHandler,IPointerDownHandler,IPointerUpHandler
{
    private Vector2Int _towerPos;
    private Vector2Int _currentPos;

    public Action<Vector2Int,TowerSO_HTY> OnChangePos;
    public Action<bool,TowerSO_HTY> SelectMode;

    public TowerSO_HTY _currentTower;
    public TowerSpawner_HTY _towerSpawner;
    public TowerGhost_HTY ghost_HTY;


    public void OnPointerDown(PointerEventData eventData)
    {
        SelectMode?.Invoke(true,_currentTower);
    }

    public void OnDrag(PointerEventData eventData)
    {
        _towerPos = new Vector2Int((int)Utility_HTY.Instance._pointerPos.x, (int)Utility_HTY.Instance._pointerPos.y);
        ghost_HTY.transform.position = (Vector3Int)_towerPos;
        _currentPos = _towerPos;
        OnChangePos?.Invoke(_currentPos,_currentTower);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        SelectMode?.Invoke(false,_currentTower);
        InputSystem.ResetDevice(Pointer.current, true);
    }
}
