using System;
using _KTH._02_Scripts.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH._02_Scripts.Shop
{
    public class ShopItem : MonoBehaviour
    {
        [SerializeField] private Button clickBtn;
        [SerializeField] private TextMeshProUGUI nameText;

        private ShopItemData itemData;
        private Action<ShopItemData> onSelectCallback;

        public void SetUp(ShopItemData data, Action<ShopItemData> onSelect)
        {
            itemData = data;
            onSelectCallback = onSelect;
            nameText.SetText(data.itemName);

            if (clickBtn != null)
            {
                clickBtn.onClick.RemoveAllListeners();
                clickBtn.onClick.AddListener(() => onSelectCallback?.Invoke(itemData));
            }
        }
    }
}
