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

        [Header("버튼")]
        [SerializeField] private Button buyBtn;
        [SerializeField] private Button closeBtn;

        private ShopItemData currentData;

        private void Awake()
        {
            buyBtn?.onClick.AddListener(OnBuyClicked);
            closeBtn?.onClick.AddListener(CloseInfo);
        }

        public void ShowInfo(ShopItemData data)
        {
            if (data == null) return;
            currentData = data;
            nameText.SetText(data.itemName);
            descText.SetText(data.description);
            priceText.SetText($"Buy({data.buyPrice:N0}G)");
            iconImage.sprite = data.iconImage;

            Panels panels = panelRoot.GetComponentInParent<Panels>(true);
            if (panels != null)
                panels.Open((int)PopupType.Shop);
            else
                panelRoot.SetActive(true);
        }

        private void OnBuyClicked()
        {
            if (currentData == null) return;
            if (ResourceManager.Instance.TrySpendResource(currentData.type, currentData.buyPrice))
            {
                Debug.Log("성공");
            }
            else
            {
                Debug.Log("실패");
            }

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
