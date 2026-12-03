using _00_Members._KTH._02_Scripts.Data;
using _KTH._02_Scripts.ShopItems;
using UnityEngine;

namespace _KTH._02_Scripts.Shop
{
    [CreateAssetMenu(fileName = "ShopData", menuName = "SO/Shop/data")]
    public class ShopItemData : ScriptableObject
    {
        public Sprite iconImage;
        public ResourceType type;
        public string itemName;
        public string description;
        public int buyPrice;
        public int count;
        public UnitDataSO character;
        public BattleItemUI waveSlotPrefab;
    }
}
