using System;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.UI
{
    public class EnhancementConfirmUI : MonoBehaviour
    {
        private Action onConfirm;

        public void Open(Action confirm)
        {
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