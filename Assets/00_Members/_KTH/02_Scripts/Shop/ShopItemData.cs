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

        // 다국어: UI 테이블의 "item_name_에셋이름" / "item_desc_에셋이름" 키를 찾고, 없으면 위에 적힌 한국어를 쓴다
        public string LocalizedName => L10n.Get($"item_name_{name}", itemName);
        public string LocalizedDescription => L10n.Get($"item_desc_{name}", description);
    }
}
