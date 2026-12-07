using System;
using UnityEngine;
using _00_Members._KTH._02_Scripts.Units.UnitComponent;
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

        protected static UnitAttackBase FindUnitAt(Vector2 position)
        {
            foreach (var attack in UnitAttackBase.ActiveUnits)
            {
                var renderer = attack.Owner?.RendererCompo;
                if (renderer == null) continue;

                foreach (var sprite in renderer.GetComponentsInChildren<SpriteRenderer>())
                {
                    if (!sprite.enabled || sprite.sprite == null) continue;
                    var bounds = sprite.bounds;
                    if (bounds.Contains(new Vector3(position.x, position.y, bounds.center.z)))
                        return attack;
                }
            }

            return null;
        }

        private static Vector2 GetWorldPosition(PointerEventData data)
        {
            if (Camera.main != null) 
                return Camera.main.ScreenToWorldPoint(data.position);
            return Vector2.zero;
        }
    }
}
