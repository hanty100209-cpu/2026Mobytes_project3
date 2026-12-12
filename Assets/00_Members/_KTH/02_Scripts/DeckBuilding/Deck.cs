using _00_Members._KTH._02_Scripts.Data;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace _KTH._02_Scripts.Deck
{
    public class Deck : MonoBehaviour
    {
        [SerializeField] private TMP_Text unitName;
        [SerializeField] private TMP_Text rankLabel;

        private Image currentPortrait;
        private UnitDataListSO unitList;
        
        public UnitDataSO CurrentUnit { get; private set; }
        public bool IsBuildDeck => CurrentUnit != null;

        private void OnEnable() => LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        private void OnDisable() => LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;

        // 언어가 바뀌면 이미 편성된 캐릭터 이름도 새 언어로 다시 쓴다
        private void OnLocaleChanged(Locale _)
        {
            if (CurrentUnit != null)
                unitName.SetText(CurrentUnit.LocalizedName);
        }

        public void Initialize(UnitDataListSO data)
        {
            currentPortrait = transform.GetChild(0).GetComponent<Image>();
            unitList = data;
            SetDeck(null);
        }

        public void SetDeck(UnitDataSO unit)
        {
            CurrentUnit = unit;
            BindCard(unitList, unit, currentPortrait, unitName, rankLabel);
        }

        internal static void BindCard(UnitDataListSO unitList, UnitDataSO unit, Image portrait, TMP_Text name, TMP_Text rank)
        {
            portrait.sprite = unit?.Visual?.Icon ?? unit?.Visual?.VisualSprite;
            portrait.enabled = portrait.sprite != null;
            name.SetText(unit == null ? string.Empty :
                unit.LocalizedName);
            rank.SetText(unit == null ? string.Empty : unit.Rank.ToString());
            var badge = rank.transform.parent.GetComponent<Image>();
            badge.gameObject.SetActive(unit != null);
            badge.sprite = unit != null ? unitList.UnitFrame(unit) : null;
        }
    }
}