using System.Collections.Generic;
using UnityEngine;

namespace _KTH._02_Scripts.Shop
{
    [CreateAssetMenu(fileName = "ShopItemList", menuName = "SO/Shop/List", order = 0)]
    public class ShopItemListSO : ScriptableObject
    {
        public List<ShopItemData> itemList = new();
        private readonly Dictionary<ShopItemData, int> _itemDict = new();

        public bool isRegister;
        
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
    }
}