using System;
using _00_Members._KTH._02_Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._JCY.Save
{
    // 저장된 전투를 이어갈지 확인한다. 취소하면 기록을 유지하고 로비에 남는다.
    public class BattleResumePopup : MonoBehaviour
    {
        [Tooltip("비워두면 팝업에 적어둔 문구를 그대로 쓴다")]
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private Button continueButton;   // 네
        [SerializeField] private Button cancelButton;

        private Panels panels;
        private Action onContinue;

        private void Awake()
        {
            continueButton.onClick.AddListener(() => Choose(true));
            cancelButton.onClick.AddListener(() => Choose(false));
        }

        private void OnDisable() => onContinue = null;

        public void Show(Panels owner, Action continueAction)
        {
            panels = owner != null ? owner : GetComponentInParent<Panels>(true);
            onContinue = continueAction;

            if (panels != null)
                panels.Open((int)PopupType.FinalWave);
            else
                gameObject.SetActive(true);

            if (messageText != null)
                messageText.SetText(L10n.Get("battle_resume_title", "마지막 웨이브부터 이어할까요?"));
            continueButton.GetComponentInChildren<TMP_Text>().text = L10n.Get("common_yes", "네");
            cancelButton.GetComponentInChildren<TMP_Text>().text = L10n.Get("common_no", "아니요");
        }

        private void Choose(bool resume)
        {
            var action = onContinue;
            onContinue = null;

            if (panels != null)
                panels.Close(gameObject);
            else
                gameObject.SetActive(false);

            if (resume) action?.Invoke();
        }
    }
}
