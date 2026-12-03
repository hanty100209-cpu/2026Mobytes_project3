using _KTH._02_Scripts.Shop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH._02_Scripts.ShopItems
{
    public class BattleItemUI : MonoBehaviour
    {
        public TextMeshProUGUI nameText;
        public Image itemIconImage;
        public TextMeshProUGUI ownedCount;
        [SerializeField] private bool compact;

        public void Init(ShopItemData data, int count)
        {
            itemIconImage.sprite = data.iconImage;
            ownedCount.SetText(compact ? count.ToString() : $"보유 {count}개");

            if (!compact)
                nameText.SetText(data.itemName);
        }
    }
}