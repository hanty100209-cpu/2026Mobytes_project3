using _00_Members._KTH._02_Scripts.Data;
using _00_Members._KTH._02_Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH._02_Scripts.Deck
{
    public class InformPopup : MonoBehaviour
    {
        [SerializeField] private Panels panels;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private Image currentPortrait;
        [SerializeField] private TMP_Text currentName;
        [SerializeField] private TMP_Text currentRank;
        [SerializeField] private Image nextPortrait;
        [SerializeField] private TMP_Text nextName;
        [SerializeField] private TMP_Text nextRank;

        public void Show(UnitDataListSO unitList, int slotNumber, UnitDataSO current, UnitDataSO next)
        {
            messageText.SetText(L10n.Get("deck_swap_confirm", "{0}번 슬롯의 캐릭터를 교체할까요?", slotNumber));

            Deck.BindCard(unitList, current, currentPortrait, currentName, currentRank);
            Deck.BindCard(unitList, next, nextPortrait, nextName, nextRank);

            panels.Open((int)PopupType.Inform);
        }

        public void Hide()
        {
            panels.Close(gameObject);
        }
    }
}