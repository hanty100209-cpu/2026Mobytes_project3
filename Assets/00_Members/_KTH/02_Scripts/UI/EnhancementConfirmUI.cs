using System;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace _00_Members._KTH._02_Scripts.UI
{
    public class EnhancementConfirmUI : MonoBehaviour
    {
        [SerializeField] private LocalizeStringEvent question;
        private Action onConfirm;

        public void Open(Action confirm, bool bulk, int targetStage, int cost)
        {
            question.StringReference.Arguments = bulk ? new object[] { targetStage, cost } : null;
            question.SetEntry(bulk ? "enhance_bulk_confirm" : "CharacterInfoPopup_Question");
            onConfirm = confirm;
            transform.SetAsLastSibling();
            gameObject.SetActive(true);
        }

        public void Confirm()
        {
            Action confirm = onConfirm;
            Close();
            confirm?.Invoke();
        }

        public void Close()
        {
            onConfirm = null;
            gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            onConfirm = null;
            if (gameObject.activeSelf)
                gameObject.SetActive(false);
        }
    }
}
