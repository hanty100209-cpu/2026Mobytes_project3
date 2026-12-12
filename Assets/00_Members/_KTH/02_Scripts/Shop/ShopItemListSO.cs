using System.Collections.Generic;
using UnityEngine;

namespace _KTH._02_Scripts.Shop
{
    [CreateAssetMenu(fileName = "ShopItemList", menuName = "SO/Shop/List", order = 0)]
    public class ShopItemListSO : ScriptableObject
    {
        public List<ShopItemData> itemList = new();
        private readonly Dictionary<ShopItemData, int> _itemDict = new();

        public void AddOne(ShopItemData data)
        {
            if (data == null)
                return;

            if (!itemList.Contains(data))
                itemList.Add(data);

            _itemDict[data] = GetCount(data) + 1;
        }
        public void Register()
        {
            foreach (var data in itemList)
            {
                if (data != null && !_itemDict.ContainsKey(data))
                    _itemDict.Add(data, data.count);
            }
        }
        
        public bool CanBuy(ShopItemData data) => GetCount(data) > 0;
        public int SubtractCount(ShopItemData data) => --_itemDict[data];
        public int GetCount(ShopItemData data)
        {
            if (data != null && _itemDict.TryGetValue(data, out int count))
                return count;
        
            return 0;
        }

        public int GetCounts(ShopItemData data) => _itemDict[data];

        // 저장/불러오기용
        public void SetCount(ShopItemData data, int count)
        {
            if (data == null)
                return;

            if (!itemList.Contains(data))
                itemList.Add(data);

            _itemDict[data] = Mathf.Max(0, count);
        }

        public void ResetCounts() => _itemDict.Clear();

        public ShopItemData FindByName(string assetName) =>
            itemList.Find(d => d != null && d.name == assetName);

        public Dictionary<string, int> ToCountMap()
        {
            var map = new Dictionary<string, int>();
            foreach (var data in itemList)
            {
                if (data != null)
                    map[data.name] = GetCount(data);
            }
            return map;
        }
    }
}