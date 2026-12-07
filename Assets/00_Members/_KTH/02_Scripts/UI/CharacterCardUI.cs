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
        [SerializeField] private int enhancementStageLevel;
        [SerializeField] private GameObject upgradeAvailable;

        private bool isCollect;
        private bool isInDeck;
        private string stageLabel = "미보유";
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
            stageLabel = $"{enhancementStageLevel} 단계";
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
            stageLabel = "미보유";
            RefreshLabel();
        }

        public void SetEnhancementState(int stage, bool canEnhance)
        {
            enhancementStageLevel = stage;
            if (isCollect)
                stageLabel = $"{stage} 단계";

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
            if (isInDeck)
            {
                enhancementStageText.SetText("편성 중");
                return;
            }

            enhancementStageText.SetText(stageLabel);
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
            stageLabel = $"{enhancementStageLevel}+ 단계";
            RefreshLabel();
        }
    }
}
