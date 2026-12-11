using System.Text;
using System.Collections.Generic;
using _00_Members._JJB.Script.Wave;
using _00_Members._KTH._02_Scripts.Data;
using _00_Members._KTH._02_Scripts.Units;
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
        [SerializeField] private ResourceTypeList rewardList;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private GameObject panel;
        [SerializeField] private CanvasGroup panelCanvasGroup;
        [SerializeField] private TMP_Text rewardText;
        [SerializeField] private RectTransform clearTitle;
        [SerializeField] private RectTransform rewardCard;
        [SerializeField] private RectTransform returnButton;
        [SerializeField] private RectTransform mvpCard;
        [SerializeField] private Image mvpPortrait;
        [SerializeField] private TMP_Text mvpName;
        [SerializeField] private TMP_Text mvpDamage;
        [SerializeField] private TMP_Text mvpKills;
        [SerializeField] private TMP_Text mvpDps;
        [SerializeField] private float fadeDuration = 0.4f;
        [SerializeField] private CanvasGroup defeatPanel;
        
        private Tween fadeTween;
        private bool hasGranted;
        private JHY_HealthModule coreHealth;
        private readonly Dictionary<UnitDataSO, (long damage, int kills)> unitStats = new();
        private float waveStartedAt = -1f;
        private float combatSeconds;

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

            if (mvpCard != null)
                JHY_HealthModule.DamageApplied += TrackDamage;

            if (JJBWaveManager.Instance != null)
            {
                JJBWaveManager.Instance.WaveCompleted += HandleWaveCompleted;
                if (mvpCard != null)
                {
                    JJBWaveManager.Instance.SpawnRequested += TrackWaveStart;
                    JJBWaveManager.Instance.OnWaveCleared += TrackWaveEnd;
                }
            }
        }

        private void OnDestroy()
        {
            if (coreHealth != null)
                coreHealth.OnDead -= ShowDefeat;
            JHY_HealthModule.DamageApplied -= TrackDamage;

            if (JJBWaveManager.Instance != null)
            {
                JJBWaveManager.Instance.WaveCompleted -= HandleWaveCompleted;
                JJBWaveManager.Instance.SpawnRequested -= TrackWaveStart;
                JJBWaveManager.Instance.OnWaveCleared -= TrackWaveEnd;
            }

            fadeTween?.Kill();
        }

        private void TrackWaveStart(JJBSpawnGroup group)
        {
            if (waveStartedAt < 0f)
                waveStartedAt = Time.time;
        }

        private void TrackWaveEnd(int stage, int wave)
        {
            if (waveStartedAt < 0f) return;
            combatSeconds += Time.time - waveStartedAt;
            waveStartedAt = -1f;
        }

        private void TrackDamage(GameObject dealer, int damage, bool killed)
        {
            if (hasGranted || dealer == null) return;

            var unit = dealer.GetComponentInParent<Unit>();
            if (unit == null || unit.Data == null) return;

            unitStats.TryGetValue(unit.Data, out var stats);
            stats.damage += damage;
            if (killed) stats.kills++;
            unitStats[unit.Data] = stats;
        }

        private bool ShowMvp()
        {
            if (mvpCard == null) return false;

            UnitDataSO bestUnit = null;
            long bestDamage = 0;
            int bestKills = 0;
            foreach (var entry in unitStats)
            {
                var (damage, kills) = entry.Value;
                if (bestUnit != null && (damage < bestDamage || (damage == bestDamage &&
                    (kills < bestKills || (kills == bestKills && entry.Key.ID >= bestUnit.ID)))))
                    continue;

                bestUnit = entry.Key;
                bestDamage = damage;
                bestKills = kills;
            }

            mvpCard.gameObject.SetActive(bestUnit != null);
            if (bestUnit == null) return false;

            mvpPortrait.sprite = bestUnit.Visual.Icon;
            mvpPortrait.enabled = mvpPortrait.sprite != null;
            mvpName.SetText(bestUnit.LocalizedName);
            double dps = combatSeconds > 0f ? bestDamage / (double)combatSeconds : 0d;
            mvpDamage.SetText($"{bestDamage:N0}");
            mvpKills.SetText($"{bestKills:N0}");
            mvpDps.SetText($"{dps:N1}");
            return true;
        }

        private void HandleWaveCompleted(bool isVictory)
        {
            if (!isVictory || hasGranted || (coreHealth != null && coreHealth.IsDead))
            {
                return;
            }

            hasGranted = true;
            SoundManager.Instance?.PlaySound("Win");
            GrantRewards();
            ShowPanel();
        }

        private void ShowDefeat()
        {
            if (hasGranted || defeatPanel.gameObject.activeSelf) return;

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

        private void GrantRewards()
        {
            if (ResourceManager.Instance == null || rewardList == null || rewardList.list == null)
            {
                return;
            }

            foreach (ResourceType type in rewardList.list)
            {
                if (type == null)
                {
                    continue;
                }

                ResourceManager.Instance.TryAddAndSaveResource(type, type.initValue);
            }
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
            motion.OnComplete(() => panelCanvasGroup.interactable = true);
            fadeTween = motion;
        }

        private void UpdateRewardText()
        {
            if (rewardText == null)
            {
                return;
            }

            if (rewardList == null || rewardList.list == null)
            {
                var tracker = CombatRewardTracker.Instance;
                int earnedCoin = tracker != null ? tracker.EarnedCoin : 0;
                rewardText.text = $"+{earnedCoin:N0}";
                return;
            }

            StringBuilder sb = new();

            foreach (ResourceType type in rewardList.list)
            {
                if (type == null || type.initValue <= 0)
                {
                    continue;
                }

                if (sb.Length > 0)
                {
                    sb.AppendLine();
                }

                // resourceName("Coin"/"Gold")은 저장 키로도 쓰이므로 그대로 두고, 화면에는 번역된 이름을 표시
                string displayName = L10n.Get("resource_" + type.resourceName, type.resourceName);
                sb.Append($"{displayName} +{type.initValue}");
            }

            rewardText.text = sb.ToString();
        }
    }
}
