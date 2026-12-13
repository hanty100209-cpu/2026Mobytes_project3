using System;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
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
        [SerializeField] private int enhancementStageLevel;
        [SerializeField] private GameObject upgradeAvailable;

        private bool isCollect;
        private bool isInDeck;
        // 화면에 보일 강화 단계 값. null이면 미보유, 아니면 "3" 또는 "3+".
        // 글 자체가 아니라 값만 들고 있다가 RefreshLabel에서 현재 언어로 문장을 만든다.
        private string stageValue;
        private Button button;
        public UnitData unit;
        private Action<UnitData> onSelected;

        private void Awake()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(Select);
            button.interactable = false; 
        }

        private void OnDestroy()
        {
            button.onClick.RemoveListener(Select);
        }

        private void OnEnable()
        {
            LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
            if (unit != null) RefreshLabel();
        }
        private void OnDisable() => LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
        private void OnLocaleChanged(Locale _) => RefreshLabel();

        public void SetUp(UnitData data, int enhancementStage, Action<UnitData> onSelect)
        {
            unit = data;
            onSelected = onSelect;
            backgroundImage.color = GetRankColor(data.Rank);

            Sprite icon = data.Visual?.Icon ?? data.Visual?.VisualSprite;
            iconImage.sprite = icon;
            iconImage.enabled = icon != null;
            ChangeImageAlpha(0.5f);

            enhancementStageLevel = enhancementStage;
            RefreshLabel();
        }

        public void Collect()
        {
            if(isCollect)
                return;
            
            isCollect = true;
            ChangeImageAlpha(1);
            button.interactable = true;
            stageValue = enhancementStageLevel.ToString();
            RefreshLabel();
        }

        // 세이브를 불러올 때 보유/미보유 상태를 양쪽으로 맞춘다.
        public void SetCollected(bool collected)
        {
            if (collected)
            {
                Collect();
                return;
            }

            isCollect = false;
            ChangeImageAlpha(0.5f);
            if (button != null)
                button.interactable = false;
            if (upgradeAvailable != null)
                upgradeAvailable.SetActive(false);
            stageValue = null;
            RefreshLabel();
        }

        public void SetEnhancementState(int stage, bool canEnhance)
        {
            enhancementStageLevel = stage;
            if (isCollect)
                stageValue = stage.ToString();

            if (upgradeAvailable != null)
                upgradeAvailable.SetActive(isCollect && canEnhance);

            RefreshLabel();
        }

        public void SetInDeck(bool value)
        {
            isInDeck = value;
            RefreshLabel();
        }

        private void RefreshLabel()
        {
            bool assigned = isInDeck && isCollect;
            enhancementStageText.color = assigned ? new Color32(255, 222, 119, 255)
                : isCollect ? Color.white : new Color32(184, 197, 212, 255);
            if (assigned)
            {
                enhancementStageText.SetText(L10n.Get("card_in_deck", "편성 중"));
                return;
            }

            enhancementStageText.SetText(stageValue == null
                ? L10n.Get("card_not_owned", "미보유")
                : L10n.Get("enhance_stage", "{0} 단계", stageValue));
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

        public void ChangeImageAlpha(float amount)
        {
            Color c = iconImage.color;
            c.a = amount;
            iconImage.color = c;
        }

        public void Upgrade()
        {
            enhancementStageLevel++;
            stageValue = $"{enhancementStageLevel}+";
            RefreshLabel();
        }
    }
}
