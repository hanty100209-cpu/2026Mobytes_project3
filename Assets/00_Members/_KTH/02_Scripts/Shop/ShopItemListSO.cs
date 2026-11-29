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
            if (isRegister) return;
            itemList.ForEach(d => _itemDict.Add(d, d.count));
            isRegister = true;
        }

        public bool CanBuy(ShopItemData data) => _itemDict[data] > 0;
        public int SubtractCount(ShopItemData data) => --_itemDict[data];
        public int GetCount(ShopItemData data) => _itemDict[data];
    }
}