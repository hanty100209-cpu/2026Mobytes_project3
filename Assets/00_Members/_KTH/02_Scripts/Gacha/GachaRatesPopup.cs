using _00_Members._KTH._02_Scripts.Data;
using TMPro;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Gacha
{
    public sealed class GachaRatesPopup : MonoBehaviour
    {
        [SerializeField] private TMP_Text rRateText;
        [SerializeField] private TMP_Text srRateText;
        [SerializeField] private TMP_Text ssrRateText;

        private void OnEnable()
        {
            rRateText.SetText("{0}%", UnitDataListSO.RRate);
            srRateText.SetText("{0}%", UnitDataListSO.SrRate);
            ssrRateText.SetText("{0}%", UnitDataListSO.SsrRate);
        }
    }
}
