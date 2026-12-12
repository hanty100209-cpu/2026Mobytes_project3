using System.Collections.Generic;
using csiimnida.CSILib.SoundManager.RunTime;
using TMPro;
using UnityEngine;

namespace _KTH._02_Scripts.Shop
{
    public class ShopUI : MonoBehaviour
    {
        [Header("데이터 목록")]
        [SerializeField] private ShopItemListSO shopItemList;
        [SerializeField] private ShopItemListSO ownedItemList;

        [Header("UI 연결")]
        [SerializeField] private Transform contentTrm;
        [SerializeField] private ShopItem shopItemTemplate;
        [SerializeField] private InformUI informUI;
        [SerializeField] private CharactorCollector characterCollector;

        public bool isCollectCharacter;

        private readonly Dictionary<ShopItemData, ShopItem> _shopItemDict = new();

        private void Start()
        {
            CreateShopSlots();
        }

        private void CreateShopSlots()
        {
            if (shopItemList == null || shopItemTemplate == null) return;
            shopItemList.Register();
            shopItemList.itemList.ForEach(MakeItem);
        }

        private void MakeItem(ShopItemData data)
        {
            if (data == null || _shopItemDict.ContainsKey(data)) return;
            var slot = Instantiate(shopItemTemplate, contentTrm);
            slot?.SetUp(data, OnItemSlotClicked);
            slot?.RefreshStock(shopItemList.GetCount(data));
            _shopItemDict.Add(data, slot);
        }
        

        public bool TryBuy(ShopItemData data)
        {
            if (data == null || !_shopItemDict.TryGetValue(data, out var card) ||
                !shopItemList.CanBuy(data) || (data.character != null && characterCollector == null))
                return false;

            if (!ResourceManager.Instance.TrySpendResource(data.type, data.buyPrice))
                return false;

            int remaining = shopItemList.SubtractCount(data);
            if (data.character != null)
                characterCollector.Collect(data.character);

            card.RefreshStock(remaining);
            
            if (!isCollectCharacter)
                ownedItemList.AddOne(data);
            SoundManager.Instance?.PlaySound("Buy");
            return true;
        }
        private void OnItemSlotClicked(ShopItemData selectedData)
        {
            informUI?.ShowInfo(selectedData, shopItemList.GetCount(selectedData), this);
        }
    }
}
