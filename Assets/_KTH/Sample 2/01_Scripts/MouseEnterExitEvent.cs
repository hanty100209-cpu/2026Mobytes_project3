using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _KTH.Sample_2._01_Scripts
{
    public class MouseEnterExitEvent : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public Action OnMouseEnter;
        public Action OnMouseExit;

        public void OnPointerEnter(PointerEventData eventData)
        {
            OnMouseEnter?.Invoke();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            OnMouseExit?.Invoke();
        }
    }
}