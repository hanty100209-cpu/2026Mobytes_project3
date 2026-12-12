using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._JCY.Save
{
    // 메인 화면 "이어하기 / 새로하기" 팝업
    public class BattleResumePopup : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button closeButton;

        private Action onContinue;
        private Action onNewGame;

        private void Awake()
        {
            if (root == null)
                root = gameObject;

            continueButton.onClick.AddListener(() => Choose(onContinue));
            newGameButton.onClick.AddListener(() => Choose(onNewGame));
            if (closeButton != null)
                closeButton.onClick.AddListener(() => Choose(null));
        }

        public void Show(int waveNumber, Action continueAction, Action newGameAction)
        {
            onContinue = continueAction;
            onNewGame = newGameAction;
            if (messageText != null)
                messageText.SetText(L10n.Get("battle_resume_msg", "{0}웨이브부터 이어서 하시겠습니까?", waveNumber));
            (root != null ? root : gameObject).SetActive(true);
        }

        private void Choose(Action action)
        {
            onContinue = null;
            onNewGame = null;
            root.SetActive(false);
            action?.Invoke();
        }
    }
}
