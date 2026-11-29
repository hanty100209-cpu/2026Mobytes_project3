using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace _KTH._02_Scripts.Shop
{
    public class ShopUI : MonoBehaviour
    {
        [Header("데이터 목록")]
        [SerializeField] private ShopItemListSO shopItemList;

        [Header("UI 연결")]
        [SerializeField] private Transform contentTrm;
        [SerializeField] private ShopItem shopItemTemplate;
        [SerializeField] private InformUI informUI;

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
            if (!shopItemList.CanBuy(data))
                return false;

            if (!ResourceManager.Instance.TrySpendResource(data.type, data.buyPrice))
                return false;

            int remaining = shopItemList.SubtractCount(data);
            _shopItemDict[data].RefreshStock(remaining);
            return true;
        }
        private void OnItemSlotClicked(ShopItemData selectedData)
        {
            informUI?.ShowInfo(selectedData, shopItemList.GetCount(selectedData), this);
        }
    }
}
