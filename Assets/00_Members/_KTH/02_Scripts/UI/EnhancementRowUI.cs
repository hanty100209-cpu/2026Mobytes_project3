using System.Text.RegularExpressions;
using _00_Members._KTH._02_Scripts.Data;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._KTH._02_Scripts.UI
{
    public sealed class EnhancementRowUI : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text stageText;
        [SerializeField] private TMP_Text effectText;
        [SerializeField] private Image statusIcon;
        [SerializeField] private Sprite lockedIcon;
        [SerializeField] private Sprite unlockedIcon;
        [SerializeField] private Image unlockFlash;

        private bool unlocked;
        private Sequence unlockAnimation;

        private static readonly Color32[] StageColors =
        {
            new Color32(87, 199, 33, 255),
            new Color32(10, 117, 209, 255),
            new Color32(196, 61, 130, 255),
            new Color32(209, 161, 20, 255),
            new Color32(186, 51, 59, 255)
        };

        public void Bind(UnitEnhancementDataSO.Stage stage, int currentStage)
        {
            stageText.SetText("+{0}", stage.number);
            effectText.SetText(string.IsNullOrWhiteSpace(stage.effectDescription)
                ? L10n.Get("effect_undecided", "효과 미정")
                : FormatEffectDescription(stage.effectDescription));

            Color stageColor = StageColors[Mathf.Clamp(stage.number - 1, 0, StageColors.Length - 1)];
            bool isNext = stage.number == currentStage + 1;
            bool isLocked = stage.number > currentStage + 1;
            background.color = isNext ? stageColor : Color.Lerp(stageColor, Color.black, isLocked ? 0.48f : 0.23f);
            effectText.color = isLocked ? new Color32(205, 213, 222, 255) : Color.white;
            unlocked = stage.number <= currentStage;
            ResetUnlockAnimation();
        }

        public void PlayUnlock(Color tint)
        {
            if (!unlocked || !isActiveAndEnabled || statusIcon == null || unlockFlash == null) return;

            ResetUnlockAnimation();
            statusIcon.sprite = lockedIcon;
            tint.a = 0.38f;
            unlockFlash.color = tint;
            RectTransform icon = statusIcon.rectTransform;

            unlockAnimation = DOTween.Sequence().SetUpdate(true);
            unlockAnimation
                .Append(icon.DOLocalRotate(new Vector3(0f, 0f, -17f), 0.1f))
                .Join(icon.DOScale(0.82f, 0.1f))
                .AppendCallback(() => statusIcon.sprite = unlockedIcon)
                .Append(icon.DOScale(1.18f, 0.12f).SetEase(Ease.OutQuad))
                .Join(icon.DOLocalRotate(Vector3.zero, 0.12f))
                .Append(icon.DOScale(1f, 0.12f))
                .Insert(0.10f, unlockFlash.DOFillAmount(1f, 0.22f).SetEase(Ease.OutQuad))
                .Insert(0.18f, unlockFlash.DOFade(0f, 0.30f))
                .OnComplete(() => unlockAnimation = null);
        }

        private void OnDisable() => ResetUnlockAnimation();

        private void ResetUnlockAnimation()
        {
            unlockAnimation?.Kill();
            unlockAnimation = null;

            if (statusIcon != null)
            {
                statusIcon.sprite = unlocked ? unlockedIcon : lockedIcon;
                statusIcon.rectTransform.localScale = Vector3.one;
                statusIcon.rectTransform.localRotation = Quaternion.identity;
            }

            if (unlockFlash != null)
            {
                unlockFlash.fillAmount = 0f;
                unlockFlash.color = Color.clear;
            }
        }

        // 강화 에셋에는 "공격력 +3 (18) · 발동 패턴 6 → 5 · 스킬 피해 +5 (32)" 처럼 한국어로 적혀 있으므로
        // 항목 이름만 UI 테이블의 번역으로 바꿔서 보여 준다 (숫자는 그대로 둔다)
        private static readonly Regex AttackPart = new(@"^공격력\s*(.*)$");
        private static readonly Regex PatternPart = new(@"^발동 패턴\s*([0-9]+)(?:\s*(?:→|->)\s*([0-9]+))?\s*$");
        private static readonly Regex SkillDamagePart = new(@"^스킬 피해\s*(.*)$");

        internal static string FormatEffectDescription(string description)
        {
            if (string.IsNullOrEmpty(description))
                return description;

            string[] parts = description.Split('·');
            for (int i = 0; i < parts.Length; i++)
                parts[i] = TranslatePart(parts[i].Trim());

            return string.Join(" · ", parts);
        }

        private static string TranslatePart(string part)
        {
            Match match = AttackPart.Match(part);
            if (match.Success)
                return $"{L10n.Get("buff_attack_damage", "공격력")} {match.Groups[1].Value}";

            match = PatternPart.Match(part);
            if (match.Success)
            {
                // "6 → 5" 이면 강화 후 값(5)을 보여 준다
                string value = match.Groups[2].Success ? match.Groups[2].Value : match.Groups[1].Value;
                return L10n.Get("skill_trigger_pattern", "발동 패턴 {0}", value);
            }

            match = SkillDamagePart.Match(part);
            if (match.Success)
                return L10n.Get("skill_damage", "스킬 피해 {0:N0}", match.Groups[1].Value);

            return part;
        }
    }
}
