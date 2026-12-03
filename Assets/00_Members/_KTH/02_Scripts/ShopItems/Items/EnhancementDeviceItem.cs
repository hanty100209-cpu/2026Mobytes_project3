using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using _KTH._02_Scripts.Shop;
using _KTH._02_Scripts.ShopItems;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.ShopItems.Items
{
    public class EnhancementDeviceItem : DragItem
    {
        private static readonly Color AvailableTint = new Color(0.68f, 0.84f, 1f);
        private static readonly Color TargetTint = new Color(0.66f, 1f, 0.42f);

        private ShopItemListSO inventory;
        private ShopItemData data;
        private BattleItemUI slot;
        private UnitAttackBase dropTarget;

        public void Init(ShopItemListSO items, ShopItemData item, BattleItemUI itemSlot)
        {
            inventory = items;
            data = item;
            slot = itemSlot;
        }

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
            dropTarget = null;
        }

        private void ShowTargets(Vector2 position)
        {
            if (inventory == null || !inventory.CanBuy(data)) return;

            var target = FindTarget(position);
            foreach (var attack in UnitAttackBase.ActiveUnits)
            {
                if (attack.EnhancementDeviceActive) continue;

                Color tint = attack == target ? TargetTint : AvailableTint;
                attack.Owner?.RendererCompo?.SetSelectionTint(tint);
            }
        }

        private static UnitAttackBase FindTarget(Vector2 position)
        {
            foreach (var attack in UnitAttackBase.ActiveUnits)
            {
                var renderer = attack.Owner?.RendererCompo;
                if (renderer != null && renderer.ContainsWorldPoint(position))
                    return attack;
            }

            return null;
        }

        private void SelectEnd(Vector2 position)
        {
            dropTarget = DroppedOnUI ? null : FindTarget(position);
            ClearSelection();
        }

        private static void ClearSelection()
        {
            foreach (var attack in UnitAttackBase.ActiveUnits)
                attack.Owner?.RendererCompo?.ClearSelectionTint();
        }

        public override void Apply()
        {
            var target = dropTarget;
            dropTarget = null;
            if (target == null || target.EnhancementDeviceActive ||
                inventory == null || !inventory.CanBuy(data)) return;

            target.EnhancementDeviceActive = true;
            target.Owner?.RendererCompo?.FlashSelectionTint(TargetTint, 0.2f);
            slot.Init(data, inventory.SubtractCount(data));
        }
    }
}
