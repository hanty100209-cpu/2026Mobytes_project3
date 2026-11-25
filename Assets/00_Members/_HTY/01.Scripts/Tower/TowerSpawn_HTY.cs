using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TowerSpawn_HTY : MonoBehaviour, IDragHandler,IPointerDownHandler,IPointerUpHandler
{
    private Vector2Int _towerPos;
    private Vector2Int _currentPos;
    
    public Action<Vector2Int> OnChangePos;
    public Action<TowerSO_HTY> OnSelect;
    public Action<TowerSO_HTY> OffSelect;

    public TowerSO_HTY _currentTower;

    private void Start()
    {
        Init();
    }

    public void Init()
    {
        Image image = transform.GetChild(0).GetComponent<Image>();
        Sprite icon = _currentTower.data != null ? _currentTower.data.Visual?.Icon : null;
        image.sprite = icon != null ? icon : _currentTower._towerSprite;
        if (icon != null)
            image.preserveAspect = true;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnSelect?.Invoke(_currentTower);
    }

    public void OnDrag(PointerEventData eventData)
    {
        _towerPos = new Vector2Int((int)Utility_HTY.Instance._pointerPos.x, (int)Utility_HTY.Instance._pointerPos.y);
        Utility_HTY.Instance._ghost.position = (Vector3Int)_towerPos;
        _currentPos = _towerPos;
        OnChangePos?.Invoke(_currentPos);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        OffSelect?.Invoke(_currentTower);
        InputSystem.ResetDevice(Pointer.current, true);
    }
}
