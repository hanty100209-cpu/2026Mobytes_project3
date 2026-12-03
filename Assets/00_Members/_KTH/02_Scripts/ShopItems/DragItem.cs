using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _KTH._02_Scripts.ShopItems
{
    public abstract class DragItem : BattleItem, IInitializePotentialDragHandler, IDragHandler, IEndDragHandler
    {
        public event Action<Vector2> Dragged;
        public event Action<Vector2> Dropped;
        
        protected bool DroppedOnUI { get; private set; }

        public void OnInitializePotentialDrag(PointerEventData data)
        {
            data.useDragThreshold = false;
        }

        public void OnDrag(PointerEventData data)
        {
            Dragged?.Invoke(GetWorldPosition(data));
        }

        public void OnEndDrag(PointerEventData data)
        {
            DroppedOnUI = data.pointerCurrentRaycast.module is GraphicRaycaster;
            Dropped?.Invoke(GetWorldPosition(data));
            Apply();
        }

        private static Vector2 GetWorldPosition(PointerEventData data)
        {
            if (Camera.main != null) 
                return Camera.main.ScreenToWorldPoint(data.position);
            return Vector2.zero;
        }
    }
}