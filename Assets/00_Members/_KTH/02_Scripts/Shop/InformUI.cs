using _00_Members._KTH._02_Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH._02_Scripts.Shop
{
    public class InformUI : MonoBehaviour
    {
        [Header("패널 루트")]
        [SerializeField] private GameObject panelRoot;

        [Header("아이템 정보 텍스트/이미지")]
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI descText;
        [SerializeField] private TextMeshProUGUI priceText;
        [SerializeField] private TextMeshProUGUI countText;

        [Header("버튼")]
        [SerializeField] private Button buyBtn;
        [SerializeField] private Button closeBtn;
        [SerializeField] private TextMeshProUGUI cancelText;

        private ShopItemData currentData;
        private ShopUI shopUI;
        private ResourceManager wallet;

        private void OnEnable()
        {
            wallet = ResourceManager.Instance;
            if (wallet != null)
                wallet.OnResourceAmountChanged += RefreshAffordability;
        }

        private void Awake()
        {
            buyBtn?.onClick.AddListener(OnBuyClicked);
            closeBtn?.onClick.AddListener(CloseInfo);
        }

        public void ShowInfo(ShopItemData data, int remaining, ShopUI shop)
        {
            if (data == null) return;
            currentData = data;
            shopUI = shop;
            nameText.SetText(data.LocalizedName);
            descText.SetText(data.LocalizedDescription);
            priceText.SetText(L10n.Get("shop_buy_price", "구매 ({0:N0}G)", data.buyPrice));
            if (cancelText != null)
                cancelText.SetText(L10n.Get("CharacterInfoPopup_Label_2", "취소"));
            iconImage.sprite = data.iconImage;
            if (countText != null)
                countText.SetText($"x{remaining}");

            Panels panels = panelRoot.GetComponentInParent<Panels>(true);
            if (panels != null)
                panels.Open((int)PopupType.Shop);
            else
                panelRoot.SetActive(true);

            RefreshAffordability();
        }

        private void RefreshAffordability()
        {
            if (currentData == null || shopUI == null)
                return;

            bool canBuy = wallet != null && currentData.type != null && shopUI.HasStock(currentData) &&
                          wallet.ResourceTypeList.list.Contains(currentData.type) &&
                          wallet.GetResourceAmount(currentData.type) >= currentData.buyPrice;
            buyBtn.interactable = canBuy;
            priceText.color = canBuy ? new Color32(12, 26, 48, 255) : new Color32(255, 224, 211, 255);
        }

        private void OnBuyClicked()
        {
            if (currentData == null || shopUI == null) return;

            if (shopUI.TryBuy(currentData))
                CloseInfo();
            else
                SceneAudio.PlayButtonFeedback("실패불가음");
        }

        public void CloseInfo()
        {
            currentData = null;
            if (panelRoot == null)
                return;

            Panels panels = panelRoot.GetComponentInParent<Panels>(true);
            if (panels != null)
                panels.Close(panelRoot);
            else
                panelRoot.SetActive(false);
        }

        private void OnDisable()
        {
            if (wallet != null)
                wallet.OnResourceAmountChanged -= RefreshAffordability;
            currentData = null;
        }
    }
}
