using System;
using _00_Members._KTH._02_Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._JCY.Save
{
    // 메인 화면 "이어하기 / 새로하기" 팝업 (Panels의 FinalWave 팝업에 붙인다)
    public class BattleResumePopup : MonoBehaviour
    {
        [Tooltip("비워두면 팝업에 적어둔 문구를 그대로 쓴다")]
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private Button continueButton;   // 네
        [SerializeField] private Button newGameButton;    // 아니오
        [SerializeField] private Button closeButton;      // 선택

        private Panels panels;
        private Action onContinue;
        private Action onNewGame;
        private bool bound;

        // 팝업이 꺼진 상태라 Awake가 아직 안 불렸을 수 있으므로 열 때 연결한다
        private void Bind()
        {
            if (bound) return;
            bound = true;

            if (continueButton != null)
                continueButton.onClick.AddListener(() => Choose(onContinue));
            if (newGameButton != null)
                newGameButton.onClick.AddListener(() => Choose(onNewGame));
            if (closeButton != null)
                closeButton.onClick.AddListener(() => Choose(null));
        }

        public void Show(Panels owner, int waveNumber, Action continueAction, Action newGameAction)
        {
            Bind();
            panels = owner != null ? owner : GetComponentInParent<Panels>(true);
            onContinue = continueAction;
            onNewGame = newGameAction;

            if (panels != null)
                panels.Open((int)PopupType.FinalWave);
            else
                gameObject.SetActive(true);

            if (messageText != null)
                messageText.SetText(L10n.Get("battle_resume_msg", "{0}웨이브부터 이어서 하시겠습니까?", waveNumber));
        }

        private void Choose(Action action)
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
