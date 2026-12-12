using System.Collections.Generic;
using _KTH._02_Scripts;
using _KTH._02_Scripts.CoreLib;
using _KTH._02_Scripts.Data;
using _KTH._02_Scripts.Shop;
using UnityEngine;

namespace _00_Members._JCY.Save
{
    // 상점 재고와 보유 아이템 개수를 저장/불러오기 한다. 씬이 바뀌어도 유지된다.
    public class ShopInventorySaver : MonoSingleton<ShopInventorySaver>, ISaveable
    {
        private const string StockKey = "ShopStock";
        private const string OwnedKey = "OwnedItems";

        [SerializeField] private ShopItemListSO shopItemList;    // ShopUI의 shopItemList와 같은 에셋
        [SerializeField] private ShopItemListSO ownedItemList;   // ShopUI/LoadManager의 ownedItemList와 같은 에셋

        private SaveManager saveManager;

        protected override void Awake()
        {
            base.Awake();
            if (Instance != this) return;

            DontDestroyOnLoad(gameObject);
            saveManager = SaveManager.Instance;
            saveManager.Register(this);
            Load(saveManager.CurrentData);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (saveManager != null)
                saveManager.Unregister(this);
        }

        public void Save(SaveData data)
        {
            if (shopItemList != null)
                data.Set(StockKey, shopItemList.ToCountMap());
            if (ownedItemList != null)
                data.Set(OwnedKey, ownedItemList.ToCountMap());
        }

        public void Load(SaveData data)
        {
            if (shopItemList != null)
            {
                shopItemList.ResetCounts();
                shopItemList.Register();   // 기본 재고로 채운 뒤 저장값으로 덮어쓰기
                Apply(shopItemList, data.Get<Dictionary<string, int>>(StockKey));
            }

            if (ownedItemList != null)
            {
                ownedItemList.ResetCounts();
                Apply(ownedItemList, data.Get<Dictionary<string, int>>(OwnedKey));
            }
        }

        private void Apply(ShopItemListSO target, Dictionary<string, int> saved)
        {
            if (saved == null) return;

            foreach (var entry in saved)
            {
                var item = (shopItemList != null ? shopItemList.FindByName(entry.Key) : null)
                           ?? target.FindByName(entry.Key);
                if (item != null)
                    target.SetCount(item, entry.Value);
            }
        }
    }
}
