using System.Linq;
using _JHY.Scripts;
using _00_Members._KTH._02_Scripts.ShopItems.Items;
using _KTH._02_Scripts.CoreLib;
using _KTH._02_Scripts.Shop;
using UnityEngine;

namespace _KTH._02_Scripts.ShopItems
{
    public class BattleItemManager : MonoSingleton<BattleItemManager>
    {
        public Transform content;
        [SerializeField] private Transform waveItemContent;
        [SerializeField] private BattleItemUI waveItemTemplate;
        [SerializeField] private TileHighlights_HTY itemHighlighter;
        [SerializeField] private JHY_HealthModule coreHealth;
        [SerializeField] private Transform placedMines;

        public void Init(ShopItemListSO ownedItems)
        {
            if (ownedItems == null)
                return;

            foreach (var data in ownedItems.itemList.Distinct())
            {
                int count = ownedItems.GetCount(data);
                if (count <= 0)
                    continue;

                var slotTemplate = data.waveSlotPrefab;
                if (slotTemplate == null)
                    slotTemplate = waveItemTemplate;

                if (waveItemContent != null && slotTemplate != null)
                {
                    var slot = Instantiate(slotTemplate, waveItemContent);
                    slot.Init(data, count);
                    if (slot.TryGetComponent(out NuclearRocketItem rocket))
                        rocket.Init(coreHealth, ownedItems, data, slot);
                    if (slot.TryGetComponent(out MineItem mine))
                        mine.Init(placedMines, itemHighlighter, ownedItems, data, slot);
                    if (slot.TryGetComponent(out CoreRepairKitItem repairKit))
                        repairKit.Init(coreHealth, ownedItems, data, slot);
                    if (itemHighlighter != null && slot.TryGetComponent(out LightningItem lightning))
                        lightning.Init(itemHighlighter, ownedItems, data, slot);
                }
            }

            if (waveItemContent != null)
                waveItemContent.gameObject.SetActive(waveItemContent.childCount > 0);
        }
    }
}
