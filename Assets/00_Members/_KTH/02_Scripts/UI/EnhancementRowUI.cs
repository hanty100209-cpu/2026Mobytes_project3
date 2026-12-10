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

        internal static string FormatEffectDescription(string description)
        {
            if (string.IsNullOrEmpty(description))
                return description;

            return Regex.Replace(description, @"[ 	]*(?:→|->)[ 	]*[0-9]+(?:\.[0-9]+)?(?:회|초|칸|%)?", "");
        }
    }
}
