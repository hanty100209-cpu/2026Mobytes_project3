using System.Collections.Generic;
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
        private SaveManager saveManager;

        private void OnEnable()
        {
            saveManager = SaveManager.Instance;
            saveManager.CurrentDataChanged += RefreshAllStock;
            RefreshAllStock();
        }

        private void OnDisable()
        {
            if (saveManager != null)
                saveManager.CurrentDataChanged -= RefreshAllStock;
        }

        private void Start()
        {
            CreateShopSlots();
        }

        // 저장 데이터를 불러온 뒤 재고 표시 갱신
        private void RefreshAllStock()
        {
            foreach (var entry in _shopItemDict)
            {
                if (entry.Value != null)
                    entry.Value.RefreshStock(shopItemList.GetCount(entry.Key));
            }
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
        

        public bool HasStock(ShopItemData data) => shopItemList.CanBuy(data);

        public bool TryBuy(ShopItemData data)
        {
            if (data == null || !_shopItemDict.TryGetValue(data, out var card) ||
                !HasStock(data) || (data.character != null && characterCollector == null) ||
                (!isCollectCharacter && ownedItemList == null))
                return false;

            if (!ResourceManager.Instance.TrySpendResource(data.type, data.buyPrice))
                return false;

            int remaining = shopItemList.SubtractCount(data);
            if (data.character != null)
                characterCollector.Collect(data.character);

            card.RefreshStock(remaining);
            
            if (!isCollectCharacter)
                ownedItemList.AddOne(data);
            if (saveManager != null)
                saveManager.Save();   // 재고, 보유 아이템, 골드 함께 저장
            SceneAudio.PlayButtonFeedback("Buy");
            return true;
        }
        private void OnItemSlotClicked(ShopItemData selectedData)
        {
            informUI?.ShowInfo(selectedData, shopItemList.GetCount(selectedData), this);
        }
    }
}
