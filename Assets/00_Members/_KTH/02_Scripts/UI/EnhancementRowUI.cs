using _00_Members._KTH._02_Scripts.Data;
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
                ? "효과 미정"
                : FormatEffectDescription(stage.effectDescription, effectText.font));

            Color stageColor = StageColors[Mathf.Clamp(stage.number - 1, 0, StageColors.Length - 1)];
            bool isNext = stage.number == currentStage + 1;
            bool isLocked = stage.number > currentStage + 1;
            background.color = isNext ? stageColor : Color.Lerp(stageColor, Color.black, isLocked ? 0.48f : 0.23f);
            effectText.color = isLocked ? new Color32(205, 213, 222, 255) : Color.white;
        }

        internal static string FormatEffectDescription(string description, TMP_FontAsset font)
        {
            if (description == null || !description.Contains('→') ||
                (font != null && font.HasCharacter('→', searchFallbacks: true)))
                return description;

            return description.Replace("→", "->");
        }
    }
}
