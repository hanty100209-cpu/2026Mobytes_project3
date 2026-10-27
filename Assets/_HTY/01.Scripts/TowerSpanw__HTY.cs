using UnityEngine;
using UnityEngine.EventSystems;

public class TowerSpanw__HTY : MonoBehaviour, IDragHandler, IDropHandler
{
    private Vector2 _originPos;
    public GameObject aa;

    private void Start()
    {
        _originPos = transform.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;//Utilti_HTY.instance._pointerPos;
    }

    public void OnDrop(PointerEventData eventData)
    {
        Instantiate(aa,Utilti_HTY.instance._pointerPos,Quaternion.identity);
        transform.position = _originPos;
    }
}
