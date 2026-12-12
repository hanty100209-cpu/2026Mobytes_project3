using System;
using _JJB.Script;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace _00_Members._JJB.Script
{
    public class JJBWaveBannerUI : MonoBehaviour
    {
        [Header("Canvas")]
        [SerializeField] private RectTransform panel;
        [SerializeField] private CanvasGroup panelCanvasGroup;
        
        [Header("Text")]
        [SerializeField] private TMP_Text waveNameText;
        [SerializeField] private RectTransform centerPoint;
        [SerializeField] private RectTransform targetPoint;
        
        [Header("Dotween")]
        [SerializeField] private float fadeDuration = 0.4f;
        [SerializeField] private float stayDuration = 1.5f;
        [SerializeField] private float moveDuration = 0.5f;
        [SerializeField] private float targetScale = 0.5f;
        
        private Sequence bannerSequence;
        private bool isFirstWave = true;
        
        private void Awake()
        {
            panel.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            JJBWaveManager.Instance.OnWaveStarted += ShowBanner;
        }

        private void OnDisable()
        {
            JJBWaveManager.Instance.OnWaveStarted -= ShowBanner;
            bannerSequence?.Kill();
        }

        public void ResetBanner()
        {
            bannerSequence?.Kill();
            isFirstWave = true;
            panel.localScale = Vector3.one;
            panelCanvasGroup.alpha = 1f;
            panel.gameObject.SetActive(false);
        }

        private void ShowBanner(JJBWaveData wave, Action onReadyToSpawn)
        {
            if (wave == null)
            {
                onReadyToSpawn?.Invoke();
                return;
            }

            bannerSequence?.Kill();
            waveNameText.text = wave.name;
            panel.gameObject.SetActive(true);

            bannerSequence = DOTween.Sequence();

            if (isFirstWave)
            {
                panel.anchoredPosition = centerPoint.anchoredPosition;
                panel.localScale = Vector3.one;
                panelCanvasGroup.alpha = 0f;
                isFirstWave = false;

                bannerSequence.Append(panelCanvasGroup.DOFade(1f, fadeDuration));
            }
            else
            {
                panelCanvasGroup.alpha = 1f;

                bannerSequence
                    .Append(panel.DOAnchorPos(centerPoint.anchoredPosition, moveDuration))
                    .Join(panel.DOScale(1f, moveDuration));            
            }

            bannerSequence
                .AppendInterval(stayDuration)
                .AppendCallback(() => onReadyToSpawn?.Invoke())
                .Append(panel.DOAnchorPos(targetPoint.anchoredPosition, moveDuration))
                .Join(panel.DOScale(targetScale, moveDuration));
        }
    }
}