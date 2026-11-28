using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH._02_Scripts.Shop
{
    public class ShopItem : MonoBehaviour
    {
        [SerializeField] private Button clickBtn;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI priceText;

        private ShopItemData itemData;
        private Action<ShopItemData> onSelectCallback;

        public void SetUp(ShopItemData data, Action<ShopItemData> onSelect)
        {
            itemData = data;
            onSelectCallback = onSelect;
            nameText.SetText(data.itemName);

            if (iconImage != null)
            {
                iconImage.sprite = data.iconImage;
                iconImage.enabled = data.iconImage != null;
            }

            if (priceText != null)
                priceText.SetText(data.buyPrice.ToString("N0"));


            if (clickBtn != null)
            {
                clickBtn.onClick.RemoveAllListeners();
                clickBtn.onClick.AddListener(() => onSelectCallback?.Invoke(itemData));
            }
        }
    }
}
