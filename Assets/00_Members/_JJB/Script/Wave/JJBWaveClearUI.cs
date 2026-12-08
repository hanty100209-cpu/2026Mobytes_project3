using DG.Tweening;
using UnityEngine;

namespace _00_Members._JJB.Script
{
    public sealed class JJBWaveClearUI : MonoBehaviour
    {
        [SerializeField] private RectTransform banner;
        [SerializeField] private CanvasGroup canvasGroup;

        private JJBWaveManager waveManager;
        private Sequence clearSequence;
        private Vector2 restingPosition;

        private void Awake()
        {
            restingPosition = banner.anchoredPosition;
            banner.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            waveManager = JJBWaveManager.Instance;
            waveManager.OnWaveCleared += ShowClear;
            waveManager.WaveBeginning += Hide;
        }

        private void OnDisable()
        {
            if (waveManager != null)
            {
                waveManager.OnWaveCleared -= ShowClear;
                waveManager.WaveBeginning -= Hide;
            }

            Hide();
        }

        private void ShowClear(int stageNumber, int waveNumber)
        {
            clearSequence?.Kill();
            banner.anchoredPosition = restingPosition;
            banner.localScale = Vector3.one * 0.82f;
            canvasGroup.alpha = 0f;
            banner.gameObject.SetActive(true);

            clearSequence = DOTween.Sequence()
                .SetUpdate(true)
                .Append(banner.DOScale(1.08f, 0.15f).SetEase(Ease.OutCubic))
                .Join(canvasGroup.DOFade(1f, 0.12f))
                .Append(banner.DOScale(1f, 0.10f))
                .AppendInterval(0.35f)
                .Append(canvasGroup.DOFade(0f, 0.20f))
                .Join(banner.DOAnchorPosY(restingPosition.y + 32f, 0.20f).SetEase(Ease.OutQuad))
                .OnComplete(() =>
                {
                    clearSequence = null;
                    banner.gameObject.SetActive(false);
                });
        }

        private void Hide()
        {
            clearSequence?.Kill();
            clearSequence = null;
            banner.gameObject.SetActive(false);
        }
    }
}
