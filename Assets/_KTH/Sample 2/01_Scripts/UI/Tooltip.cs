using System;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _KTH.Sample_2._01_Scripts.UI
{
    public class Tooltip : MonoBehaviour
    {
        private RectTransform _background;
        private RectTransform _rect;
        private TextMeshProUGUI _text;
        private Vector2 padding = new(8, 8);

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            _text = GetComponentInChildren<TextMeshProUGUI>();
            _background = transform.Find("Background").GetComponent<RectTransform>();
        }

        private void Start()
        {
            Hide();
        }

        private void Update()
        {
            _rect.anchoredPosition = Mouse.current.position.ReadValue();
        }

        public void SetText(string text)
        {
            _text.text = text;
            _text.ForceMeshUpdate();

            var textSize = _text.GetRenderedValues(false);

            _background.sizeDelta = textSize;
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void Show(string text)
        {
            gameObject.SetActive(true);
            SetText(text);
            LifeTask().Forget();
        }

        private async UniTask LifeTask()
        {
            var canceled = await UniTask.Delay(
                TimeSpan.FromSeconds(2f),
                cancellationToken: this.GetCancellationTokenOnDestroy()
            ).SuppressCancellationThrow();

            if (canceled) return;
        }
    }
}