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
        private JJBWaveManager waves;
        private Action ready;
        private bool isFirstWave = true;
        
        private void Awake()
        {
            panel.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            waves = JJBWaveManager.Instance;
            waves.WaveBeginning += ShowWaveNumber;
            waves.OnWaveStarted += ShowBanner;
            waves.OnWaveCleared += ShowNextWave;
        }

        private void OnDisable()
        {
            if (waves != null)
            {
                waves.WaveBeginning -= ShowWaveNumber;
                waves.OnWaveStarted -= ShowBanner;
                waves.OnWaveCleared -= ShowNextWave;
            }
            ResetBanner();
        }

        private void ShowNextWave(int stage, int nextWave) => waveNameText.text = L10n.Get("combat_wave", "Wave {0}", nextWave);

        // 무한 웨이브는 스폰 대기 연출 없이 바로 시작하므로 공통 시작 이벤트에서 번호를 표시한다.
        private void ShowWaveNumber()
        {
            waveNameText.text = L10n.Get("combat_wave", "Wave {0}", waves.CurrentWaveNumber);
            panel.position = targetPoint.position;
            panel.localScale = Vector3.one * targetScale;
            panelCanvasGroup.alpha = 1f;
            panel.gameObject.SetActive(true);
        }

        // 연출이 중간에 중단되어도 웨이브 소환 대기를 한 번만 해제한다.
        private void ReleaseSpawn()
        {
            var callback = ready;
            ready = null;
            callback?.Invoke();
        }

        public void ResetBanner()
        {
            bannerSequence?.Kill();
            isFirstWave = true;
            if (panel == null || panelCanvasGroup == null) return;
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
            ready = onReadyToSpawn;

            bannerSequence = DOTween.Sequence().OnKill(ReleaseSpawn);

            if (isFirstWave)
            {
                panel.position = centerPoint.position;
                panel.localScale = Vector3.one * 0.9f;
                panelCanvasGroup.alpha = 0f;
                isFirstWave = false;

                bannerSequence.Append(panelCanvasGroup.DOFade(1f, fadeDuration))
                    .Join(panel.DOScale(1f, fadeDuration).SetEase(Ease.OutBack, 1.2f));
            }
            else
            {
                panelCanvasGroup.alpha = 1f;

                bannerSequence
                    .Append(panel.DOMove(centerPoint.position, moveDuration).SetEase(Ease.OutCubic))
                    .Join(panel.DOScale(1f, moveDuration));
            }

            bannerSequence
                .AppendInterval(stayDuration)
                .AppendCallback(ReleaseSpawn)
                .Append(panel.DOMove(targetPoint.position, moveDuration).SetEase(Ease.InOutCubic))
                .Join(panel.DOScale(targetScale, moveDuration));
        }
    }
}
