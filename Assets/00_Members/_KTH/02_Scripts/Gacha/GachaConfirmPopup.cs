using _00_Members._JCY._01._Script.Gacha;
using _00_Members._KTH._02_Scripts.UI;
using _00_Members._Tutorial;
using TMPro;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Gacha
{
    public class GachaConfirmPopup : MonoBehaviour
    {
        private const int SingleDrawCost = 300;
        private const string ConfirmationMessage = "뽑기를 정말로\n진행하시겠습니까?";

        [SerializeField] private Panels panels;
        [SerializeField] private GachaManager_JCY gachaManager;
        [SerializeField] private ResourceType currency;
        [SerializeField] private TMP_Text confirmationText;
        [SerializeField] private TMP_Text costText;

        private int drawCount;

        public void Open(int count)
        {
            if ((count != 1 && count != 10) || gachaManager.IsDrawing)
                return;

            drawCount = count;
            confirmationText.SetText(L10n.Get("gacha_confirm", ConfirmationMessage));
            costText.SetText(TutorialEvents.FreeGacha ? L10n.Get("gacha_free", "무료") : (count * SingleDrawCost).ToString("N0"));
            panels.Open((int)PopupType.BuyGacha);
        }

        public void Confirm()
        {
            if (drawCount == 0 || gachaManager.IsDrawing)
                return;

            // 튜토리얼 무료 뽑기 (1번만)
            if (TutorialEvents.FreeGacha)
            {
                TutorialEvents.FreeGacha = false;
                if (drawCount == 10) gachaManager.TenGachaStart();
                else gachaManager.OneGachaStart();
                panels.Close(gameObject);
                return;
            }

            if (!gachaManager.TryPaidDraw(drawCount, currency, drawCount * SingleDrawCost))
            {
                confirmationText.SetText(L10n.Get("gold_not_enough", "골드가 부족합니다."));
                return;
            }

            panels.Close(gameObject);
        }

        private void OnDisable()
        {
            drawCount = 0;
        }
    }
}
