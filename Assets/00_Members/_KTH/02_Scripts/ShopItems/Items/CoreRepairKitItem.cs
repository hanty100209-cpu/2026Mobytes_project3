using System.Collections;
using _JHY.Scripts;
using _KTH._02_Scripts.Shop;
using _KTH._02_Scripts.ShopItems;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.ShopItems.Items
{
    public class CoreRepairKitItem : BtnItem
    {
        private JHY_HealthModule core;
        private ShopItemListSO inventory;
        private ShopItemData data;
        private BattleItemUI slot;

        public void Init(JHY_HealthModule target, ShopItemListSO items, ShopItemData item, BattleItemUI itemSlot)
        {
            core = target;
            inventory = items;
            data = item;
            slot = itemSlot;
            btn.interactable = core != null;
        }

        public override void Apply()
        {
            if (core == null || !core.CanHeal || !inventory.CanBuy(data)) return;

            int remaining = inventory.SubtractCount(data);
            SceneAudio.PlayButtonFeedback("CoreRepair");
            slot.Init(data, remaining);
            btn.interactable = remaining > 0;
            StartCoroutine(Repair());
        }

        private IEnumerator Repair()
        {
            var interval = new WaitForSeconds(1f);
            for (int tick = 0; tick < 3; tick++)
            {
                yield return interval;
                if (core == null || core.IsDead) yield break;
                core.Heal(30);
            }
        }
    }
}
