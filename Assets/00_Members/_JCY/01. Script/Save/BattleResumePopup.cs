using System;
using _00_Members._KTH._02_Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._JCY.Save
{
    // 저장된 전투를 이어갈지 확인한다.
    // 아니요를 누르면 경고 팝업(PopUpManager)을 띄우고, 확인하면 기록을 지우고 처음부터 전투를 시작한다.
    public class BattleResumePopup : MonoBehaviour
    {
        [Tooltip("비워두면 팝업에 적어둔 문구를 그대로 쓴다")]
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private Button continueButton;   // 네 (이어하기)
        [SerializeField] private Button cancelButton;     // 아니요 (새로 시작)

        [Header("아니요 경고 팝업")]
        [Tooltip("PopUp 컴포넌트가 붙은 경고 팝업. Panels 아래, 이 팝업보다 아래쪽(나중 순서)에 둔다. 비워두면 경고 없이 바로 새로 시작한다")]
        [SerializeField] private PopUp newGameWarnPopUp;

        private Panels panels;
        private Action onContinue;
        private Action onNewGame;

        private void Awake()
        {
            continueButton.onClick.AddListener(Continue);
            cancelButton.onClick.AddListener(AskNewGame);
        }

        private void OnDisable()
        {
            onContinue = null;
            onNewGame = null;
            if (newGameWarnPopUp != null && newGameWarnPopUp.gameObject.activeSelf)
                PopUpManager.Instance.Close(newGameWarnPopUp);
        }

        public void Show(Panels owner, Action continueAction, Action newGameAction)
        {
            panels = owner != null ? owner : GetComponentInParent<Panels>(true);
            onContinue = continueAction;
            onNewGame = newGameAction;

            if (newGameWarnPopUp != null)
                newGameWarnPopUp.gameObject.SetActive(false);

            if (panels != null)
                panels.Open((int)PopupType.FinalWave);
            else
                gameObject.SetActive(true);

            if (messageText != null)
                messageText.SetText(L10n.Get("battle_resume_title", "마지막 웨이브부터 이어할까요?"));
            continueButton.GetComponentInChildren<TMP_Text>().text = L10n.Get("common_yes", "네");
            cancelButton.GetComponentInChildren<TMP_Text>().text = L10n.Get("common_no", "아니요");
        }

        private void Continue() => Finish(onContinue);

        // 이어하기 팝업은 그대로 두고 그 위에 경고를 띄운다. 확인 → 새로 시작, 취소(있으면) → 경고만 닫힘
        private void AskNewGame()
        {
            if (newGameWarnPopUp == null)
            {
                Finish(onNewGame);
                return;
            }

            newGameWarnPopUp.transform.SetAsLastSibling();   // 이어하기 팝업보다 위에 보이게
            PopUpManager.Instance.Show(newGameWarnPopUp,
                L10n.Get("battle_resume_newgame_warn", "1웨이브부터 다시 시작하며,\n전투 보상은 사라집니다."),
                onYes: () => Finish(onNewGame));
        }

        private void Finish(Action action)
        {
            onContinue = null;
            onNewGame = null;

            if (panels != null)
                panels.Close(gameObject);
            else
                gameObject.SetActive(false);

            action?.Invoke();
        }
    }
}
