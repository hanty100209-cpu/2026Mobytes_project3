using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnitData = _00_Members._KTH._02_Scripts.Data.UnitDataSO;

namespace _00_Members._KTH._02_Scripts.UI
{
    [RequireComponent(typeof(Button))]
    public sealed class CharacterCardUI : MonoBehaviour
    {
        [Header("Rank Background")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Color rareBackground = new Color32(107, 127, 157, 255);
        [SerializeField] private Color superRareBackground = new Color32(132, 95, 175, 255);
        [SerializeField] private Color ultraRareBackground = new Color32(181, 131, 49, 255);

        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI enhancementStageText;

        private Button button;
        private UnitData unit;
        private Action<UnitData> onSelected;

        private void Awake()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(Select);
        }

        private void OnDestroy()
        {
            button.onClick.RemoveListener(Select);
        }

        public void SetUp(UnitData data, int enhancementStage, Action<UnitData> onSelect)
        {
            unit = data;
            onSelected = onSelect;
            backgroundImage.color = GetRankColor(data.Rank);

            Sprite icon = data.Visual?.Icon ?? data.Visual?.VisualSprite;
            iconImage.sprite = icon;
            iconImage.enabled = icon != null;
            enhancementStageText.SetText("+{0}", enhancementStage);
        }

        private Color GetRankColor(UnitRank rank)
        {
            return rank switch
            {
                UnitRank.SR => superRareBackground,
                UnitRank.SSR => ultraRareBackground,
                _ => rareBackground
            };
        }

        private void Select()
        {
            if (unit != null)
                onSelected?.Invoke(unit);
        }
    }
}
