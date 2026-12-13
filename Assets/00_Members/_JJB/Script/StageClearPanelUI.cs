using _00_Members._JJB.Script.Statistics;
using _JHY.Scripts;
using _JJB.Script;
using UnityEngine.UI;
using DG.Tweening;
using _KTH._02_Scripts.Combat;
using TMPro;
using UnityEngine;
using _KTH._02_Scripts.Loading;
using csiimnida.CSILib.SoundManager.RunTime;

namespace _00_Members._JJB.Script
{
    public class StageClearPanelUI : MonoBehaviour
    {
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private GameObject panel;
        [SerializeField] private CanvasGroup panelCanvasGroup;
        [SerializeField] private TMP_Text rewardText;
        [SerializeField] private RectTransform clearTitle;
        [SerializeField] private RectTransform rewardCard;
        [SerializeField] private RectTransform returnButton;
        [SerializeField] private RectTransform statsButton;
        [SerializeField] private RectTransform mvpCard;
        [SerializeField] private Image mvpPortrait;
        [SerializeField] private TMP_Text mvpName;
        [SerializeField] private TMP_Text mvpDamage;
        [SerializeField] private TMP_Text mvpKills;
        [SerializeField] private TMP_Text mvpDps;
        [SerializeField] private TMP_Text damageLabel;
        [SerializeField] private TMP_Text killsLabel;
        [SerializeField] private float fadeDuration = 0.4f;
        [SerializeField] private CanvasGroup defeatPanel;
        
        private Tween fadeTween;
        private bool hasGranted;
        private JHY_HealthModule coreHealth;
        private JJBWaveManager waves;
        [SerializeField] private CombatStatsTracker statsTracker;

        private void Awake()
        {
            panel.SetActive(false);
        }

        private void Start()
        {
            if (defeatPanel != null)
            {
                var tower = FindAnyObjectByType<Tower>();
                if (tower != null)
                {
                    coreHealth = tower.HealthCompo;
                    if (coreHealth != null)
                        coreHealth.OnDead += ShowDefeat;
                }
            }

            waves = JJBWaveManager.Instance;
            waves.WaveCompleted += HandleWaveCompleted;
        }

        private void OnDestroy()
        {
            if (coreHealth != null)
                coreHealth.OnDead -= ShowDefeat;
            if (waves != null)
                waves.WaveCompleted -= HandleWaveCompleted;

            fadeTween?.Kill();
        }

        private bool ShowMvp()
        {
            if (mvpCard == null) return false;

            // 이어하기로 복구된 피해량과 전투 시간까지 통계창과 동일하게 표시한다.
            var stats = statsTracker != null ? statsTracker.GetSortedStats() : null;
            bool hasMvp = stats != null && stats.Count > 0;
            mvpCard.gameObject.SetActive(hasMvp);
            if (!hasMvp) return false;

            var mvp = stats[0];
            mvpPortrait.sprite = mvp.Unit.Visual.Icon;
            mvpPortrait.enabled = mvpPortrait.sprite != null;
            mvpName.SetText(mvp.Unit.LocalizedName);
            if (damageLabel != null) damageLabel.text = L10n.Get("combat_damage", "Damage");
            if (killsLabel != null) killsLabel.text = L10n.Get("combat_kills", "Kills");
            mvpDamage.SetText($"{mvp.Damage:N0}");
            mvpKills.SetText($"{mvp.Kills:N0}");
            mvpDps.SetText($"{mvp.Dps:N1}");
            return true;
        }

        private void HandleWaveCompleted(bool isVictory)
        {
            if (!isVictory || hasGranted || (coreHealth != null && coreHealth.IsDead))
            {
                return;
            }

            hasGranted = true;
            GetComponent<JJBWaveBannerUI>()?.ResetBanner();
            SoundManager.Instance?.PlaySound("Win");
            ShowPanel();
        }

        private void ShowDefeat()
        {
            if (hasGranted || defeatPanel.gameObject.activeSelf) return;

            GetComponent<JJBWaveBannerUI>()?.ResetBanner();
            FindAnyObjectByType<JJBCombatStateMachine>()?.LoseGame();
            SoundManager.Instance?.PlaySound("Lose");
            Time.timeScale = 0f;
            resultPanel.SetActive(true);
            defeatPanel.alpha = 0f;
            defeatPanel.interactable = false;
            defeatPanel.gameObject.SetActive(true);
            fadeTween = defeatPanel.DOFade(1f, fadeDuration).SetUpdate(true)
                .OnComplete(() => defeatPanel.interactable = true);
        }

        public void RestartStage()
        {
            var loader = LoadManager.Instance;
            if (loader == null || loader.CurrentStageNum < 1) return;

            defeatPanel.interactable = false;
            Time.timeScale = 1f;
            loader.LoadStage(loader.CurrentStageNum);
        }
        
        private void ShowPanel()
        {
            UpdateRewardText();
            bool hasMvp = ShowMvp();
            if (resultPanel != null)
                resultPanel.SetActive(true);
            panel.SetActive(true);

            if (panelCanvasGroup == null) return;

            fadeTween?.Kill();
            panelCanvasGroup.alpha = 0f;
            panelCanvasGroup.interactable = false;

            var motion = DOTween.Sequence().SetUpdate(true);
            motion.Append(panelCanvasGroup.DOFade(1f, fadeDuration));
            if (clearTitle != null)
                motion.Insert(0f, clearTitle.DOScale(1f, 0.32f).From(Vector3.one * 0.76f).SetEase(Ease.OutBack));
            if (hasMvp)
                motion.Insert(0.18f, mvpCard.DOScale(1f, 0.28f).From(Vector3.zero).SetEase(Ease.OutBack));
            float rewardDelay = hasMvp ? 0.38f : 0.18f;
            if (rewardCard != null)
                motion.Insert(rewardDelay, rewardCard.DOScale(1f, 0.3f).From(Vector3.zero).SetEase(Ease.OutBack));
            if (returnButton != null)
                motion.Insert(rewardDelay + 0.16f, returnButton.DOScale(1f, 0.24f).From(Vector3.zero).SetEase(Ease.OutBack));
            if (statsButton != null)
                motion.Insert(rewardDelay + 0.16f, statsButton.DOScale(1f, 0.24f).From(Vector3.zero).SetEase(Ease.OutBack));
            motion.OnComplete(() => panelCanvasGroup.interactable = true);
            fadeTween = motion;
        }

        private void UpdateRewardText()
        {
            if (rewardText == null)
            {
                return;
            }

            var tracker = CombatRewardTracker.Instance;
            int earnedCoin = tracker != null ? tracker.EarnedCoin : 0;
            rewardText.text = $"+{earnedCoin:N0}";
        }
    }
}
