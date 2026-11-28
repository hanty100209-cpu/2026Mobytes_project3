using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class TowerSpawn_HTY : MonoBehaviour, IDragHandler,IPointerDownHandler,IPointerUpHandler
{
    private Vector2Int _towerPos;
    private Vector2Int _currentPos;
    
    public Action<Vector2Int> OnChangePos;
    public Action<TowerSO_HTY> OnSelect;
    public Action<TowerSO_HTY> OffSelect;

    public TowerSO_HTY _currentTower;
    
    [SerializeField] private Image cardIcon;
    [SerializeField] private TMP_Text cardName;
    [SerializeField] private TMP_Text rankText;
    [SerializeField] private Image rankBadge;
    [SerializeField] private Image cardFrame;

    public void Init()
    {
        if (_currentTower == null) return;

        var unit = _currentTower.data;
        cardIcon.sprite = unit.Visual?.Icon;

        cardName.text = unit.Name;
        rankText.text = unit.Rank.ToString();

        var sprite = Utility_HTY.Instance.unitList.UnitFrame(unit);
        rankBadge.sprite = sprite;
        cardFrame.sprite = sprite;
        rankBadge.gameObject.SetActive(unit != null);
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
