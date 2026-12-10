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
        [SerializeField] private GameObject checkSell;
        [SerializeField] private TextMeshProUGUI countText;

        private ShopItemData itemData;
        private Action<ShopItemData> onSelectCallback;

        public void SetUp(ShopItemData data, Action<ShopItemData> onSelect)
        {
            itemData = data;
            onSelectCallback = onSelect;
            nameText.SetText(data.LocalizedName);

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
        
        public void RefreshStock(int remaining)
        {
            countText.SetText($"x{remaining}");

            if (remaining == 0)
                Check();
        }

        public void Check()
        {
            clickBtn.interactable = false;
            checkSell.SetActive(true);
        }
    }
}
