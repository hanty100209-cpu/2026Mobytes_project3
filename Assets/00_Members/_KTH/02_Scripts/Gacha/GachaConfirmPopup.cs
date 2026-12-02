using _00_Members._JCY._01._Script.Gacha;
using _00_Members._KTH._02_Scripts.UI;
using TMPro;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Gacha
{
    public class GachaConfirmPopup : MonoBehaviour
    {
        private const int SingleDrawCost = 300;

        [SerializeField] private Panels panels;
        [SerializeField] private GachaManager_JCY gachaManager;
        [SerializeField] private TMP_Text costText;

        private int drawCount;

        public void Open(int count)
        {
            drawCount = count;
            costText.SetText((count * SingleDrawCost).ToString("N0"));
            panels.Open((int)PopupType.BuyGacha);
        }

        public void Confirm()
        {
            int count = drawCount;
            if (count == 0)
                return;

            panels.Close(gameObject);
            if (count == 1)
                gachaManager.OneGachaStart();
            else if (count == 10)
                gachaManager.TenGachaStart();
        }

        private void OnDisable()
        {
            drawCount = 0;
        }
    }
}
