using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MapSKillDrager_HTY : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    private Vector2Int _skillPos;
    private Vector2Int _currentPos;

    public Action<Vector2Int> OnChangePo;
    public Action<MapSkillSO_HTY> OnSelec;
    public Action<MapSkillSO_HTY> OffSelec;

    public MapSkillSO_HTY _currentSkill;

    private void Start()
    {
        Init();
    }

    public void Init()
    {
        GetComponent<Image>().sprite = _currentSkill._icon;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnSelec?.Invoke(_currentSkill);
    }

    public void OnDrag(PointerEventData eventData)
    {
        _skillPos = new Vector2Int((int)Utility_HTY.Instance._pointerPos.x, (int)Utility_HTY.Instance._pointerPos.y);
        Utility_HTY.Instance._ghost.position = (Vector3Int)_skillPos;
        _currentPos = _skillPos;
        OnChangePo?.Invoke(_currentPos);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        OffSelec?.Invoke(_currentSkill);
        InputSystem.ResetDevice(Pointer.current, true);
    }
}
