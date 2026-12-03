using _00_Members._KTH._02_Scripts.Units;
using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using _KTH._02_Scripts.ShopItems;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.ShopItems.Items
{
    public class MagnifierItem : DragItem
    {
        private static readonly Color AvailableTint = new Color(0.68f, 0.84f, 1f);
        private static readonly Color TargetTint = new Color(0.66f, 1f, 0.42f);

        private Vector2 dropPosition;

        private void OnEnable()
        {
            Dragged += ShowTargets;
            Dropped += SelectEnd;
        }

        private void OnDisable()
        {
            Dragged -= ShowTargets;
            Dropped -= SelectEnd;
            ClearSelection();
        }

        private void ShowTargets(Vector2 position)
        {
            Unit target = null;
            foreach (var hit in Physics2D.OverlapPointAll(position))
            {
                target = hit.GetComponentInParent<Unit>();
                if (target != null && target.AttackCompo != null) break;
            }

            foreach (var attack in UnitAttackBase.ActiveUnits)
            {
                if (attack.MagnifierActive) continue;
                Color tint = attack.Owner == target ? TargetTint : AvailableTint;
                attack.Owner?.RendererCompo?.SetSelectionTint(tint);
            }
        }

        private void SelectEnd(Vector2 position)
        {
            dropPosition = position;
            ClearSelection();
        }

        private static void ClearSelection()
        {
            foreach (var attack in UnitAttackBase.ActiveUnits)
                attack.Owner?.RendererCompo?.ClearSelectionTint();
        }

        public override void Apply()
        {
            if (DroppedOnUI) return;

            foreach (var hit in Physics2D.OverlapPointAll(dropPosition))
            {
                var attack = hit.GetComponentInParent<Unit>()?.AttackCompo;
                if (attack == null) continue;
                if (attack.MagnifierActive) return;

                attack.MagnifierActive = true;
                // 수량 1개 차감은 여기서.
                return;
            }
        }
    }
}
