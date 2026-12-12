using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using _00_Members._KTH._02_Scripts.Data;

public class UnitSpawn_HTY : MonoBehaviour, IBeginDragHandler, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    private Vector2Int _unitPos;
    private Vector2Int _currentPos;
    
    public Action<Vector2Int> OnChangePos;
    public Action<UnitDataSO> OnSelect;
    public Action<UnitDataSO> OnDragStarted;
    public Action<UnitDataSO> OnDragCancelled;
    public Action<UnitDataSO> OffSelect;
    private bool dragging;

    public UnitDataSO _currentUnit;
    
    [SerializeField] private Image cardIcon;
    [SerializeField] private TMP_Text rankText;
    [SerializeField] private Image rankBadge;
    [SerializeField] private Image cardFrame;

    public void Init()
    {
        if (_currentUnit == null) return;

        var unit = _currentUnit;
        cardIcon.sprite = unit.Visual?.Icon;
        rankText.text = unit.Rank.ToString();

        var sprite = Utility_HTY.Instance.unitList.UnitFrame(unit);
        rankBadge.sprite = sprite;
        cardFrame.sprite = sprite;
        rankBadge.gameObject.SetActive(unit != null);
    }

    public void Init(UnitDataSO unitData)
    {
        var unit = unitData;
        cardIcon.sprite = unit.Visual?.Icon;
        rankText.text = unit.Rank.ToString();

        var sprite = Utility_HTY.Instance.unitList.UnitFrame(unit);
        cardFrame.sprite = sprite;
        _currentUnit = unitData;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnSelect?.Invoke(_currentUnit);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _currentPos = new Vector2Int(int.MinValue, int.MinValue);
        dragging = true;
        OnDragStarted?.Invoke(_currentUnit);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 world = Utility_HTY.Instance._mainCam.ScreenToWorldPoint(eventData.position);
        _unitPos = Vector2Int.RoundToInt(world);
        if (_currentPos != _unitPos)
        {
            Utility_HTY.Instance._ghost.position = (Vector3Int)_unitPos;
            _currentPos = _unitPos;
            OnChangePos?.Invoke(_currentPos);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        dragging = false;
        OffSelect?.Invoke(_currentUnit);
    }

    private void OnDisable() => CancelDrag();

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) CancelDrag();
    }

    private void CancelDrag()
    {
        if (!dragging) return;

        dragging = false;
        OnDragCancelled?.Invoke(_currentUnit);
    }
}
