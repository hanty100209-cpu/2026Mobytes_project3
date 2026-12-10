using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace _KTH._02_Scripts.Loading
{
    public class LoadingUI : MonoBehaviour
    {
        [SerializeField] private Slider _progressBar;
        [SerializeField] private TipList tips;
        [SerializeField] private TextMeshProUGUI tipText;
        [SerializeField] private TextMeshProUGUI progressText;

        private LoadManager loadManager;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            loadManager = LoadManager.Instance;
            loadManager.OnProgressChanged += UpdateProgress;
            loadManager.StartLoadingProcess();

            if (tips != null && tips.list != null && tips.list.Length > 0 && tipText != null)
            {
                TipData tip = tips.list[Random.Range(0, tips.list.Length)];
                if (tip != null)
                    tipText.SetText(L10n.Get("loading_tip", "팁: {0}", tip.tipDescription));
            }
        }

        private void OnDestroy()
        {
            if (loadManager != null)
                loadManager.OnProgressChanged -= UpdateProgress;
        }

        private void UpdateProgress(float value)
        {
            if (_progressBar != null)
            {
                progressText.SetText($"{value * 100:0}%");
                _progressBar.value = value;
            }
        }
    }
}
