using System;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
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

        private void OnEnable()
        {
            LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
            if (itemData != null)
                nameText.SetText(itemData.LocalizedName);
        }
        private void OnDisable() => LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;

        // 언어가 바뀌면 이미 그려진 이름도 새 언어로 다시 쓴다
        private void OnLocaleChanged(Locale _)
        {
            if (itemData != null)
                nameText.SetText(itemData.LocalizedName);
        }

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
            bool inStock = remaining > 0;
            clickBtn.interactable = inStock;
            checkSell.SetActive(!inStock);
            countText.enabled = inStock;
            if (inStock)
                countText.SetText($"x{remaining}");
        }

        public void Check() => RefreshStock(0);
    }
}
