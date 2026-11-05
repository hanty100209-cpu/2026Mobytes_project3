using System.Collections.Generic;
using UnityEngine;

namespace _KTH._02_Scripts.Shop
{
    public class ShopUI : MonoBehaviour
    {
        [Header("데이터 목록")]
        [SerializeField] private List<ShopItemData> shopItemList = new();

        [Header("UI 연결")]
        [SerializeField] private Transform contentTrm;
        [SerializeField] private ShopItem shopItemTemplate;
        [SerializeField] private InformUI informUI;

        private void Start()
        {
            CreateShopSlots();
        }

        private void CreateShopSlots()
        {
            if (shopItemList == null || shopItemTemplate == null) return;

            shopItemList.ForEach(MakeItem);
        }

        private void MakeItem(ShopItemData data)
        {
            if (data == null) return;
            var slot = Instantiate(shopItemTemplate, contentTrm);
            slot?.SetUp(data, OnItemSlotClicked);
        }

        private void OnItemSlotClicked(ShopItemData selectedData)
        {
            informUI?.ShowInfo(selectedData);
        }
    }
}
