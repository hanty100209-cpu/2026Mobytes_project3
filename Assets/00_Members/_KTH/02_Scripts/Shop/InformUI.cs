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

        private ShopItemData currentData;
        private ShopUI shopUI;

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
            if (buyBtn != null)
                buyBtn.interactable = remaining > 0;
            iconImage.sprite = data.iconImage;
            countText.SetText($"x{remaining}");

            Panels panels = panelRoot.GetComponentInParent<Panels>(true);
            if (panels != null)
                panels.Open((int)PopupType.Shop);
            else
                panelRoot.SetActive(true);
        }

        private void OnBuyClicked()
        {
            if (currentData == null || shopUI == null) return;

            if (shopUI.TryBuy(currentData))
                CloseInfo();
            else
                csiimnida.CSILib.SoundManager.RunTime.SoundManager.Instance?.PlaySound("실패불가음");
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
            currentData = null;
        }
    }
}
