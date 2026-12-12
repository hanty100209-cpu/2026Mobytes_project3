using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Units;
using _KTH._02_Scripts.CoreLib;
using _KTH._02_Scripts.UnitBuff;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._KTH._02_Scripts.UI
{
    public class UnitBuffInfoUI : MonoSingleton<UnitBuffInfoUI>
    {
        [SerializeField] private GameObject popup;
        [SerializeField] private TextMeshProUGUI unitNameText, stageText, progressText;
        [SerializeField] private List<GameObject> effectRows;
        [SerializeField] private Image progressFill;

        private UnitBuffInput input;
        private Unit displayedUnit;

        public float xOffset;
        public float yOffset;

        public bool isOpen => popup.activeSelf;

        private Camera mainCam;

        public bool ClosedOnPress { get; private set; }

        private UnitAttackRange_HTY _attackRange;

        protected override void Awake()
        {
            base.Awake();
            mainCam = Camera.main;

            input = GetComponent<UnitBuffInput>();
            input.OnClicked += HandlePress;
        }

        protected override void OnDestroy()
        {
            if (input != null)
                input.OnClicked -= HandlePress;

            base.OnDestroy();
        }

        private void HandlePress()
        {
            ClosedOnPress = isOpen;

            if (ClosedOnPress)
                Hide();
        }

        public void Show(Unit unit)
        {
            Vector2 anchorPos = mainCam.WorldToScreenPoint(unit.CenterPosition);
            popup.GetComponent<RectTransform>().position = new Vector2(anchorPos.x + xOffset, anchorPos.y + yOffset);
            displayedUnit = unit;
            //사거리
            _attackRange = unit.GetComponentInChildren<UnitAttackRange_HTY>();
            _attackRange.Show();
            popup.SetActive(true);
            RefreshIfShowing(unit);
        }

        public void RefreshIfShowing(Unit unit)
        {
            if (!isOpen || displayedUnit != unit) return;

            UpdateProgress(unit.BuffInfo);
            ShowEffects(unit);
        }
        
        private void UpdateProgress(UnitBuffInfo info)
        {
            unitNameText.SetText(info.UnitName);
            stageText.SetText(L10n.Get("absorb_stage", "흡수 {0}단계", info.Stage));
            progressText.SetText(info.Required > 0 ? $"{info.Progress} / {info.Required}" : L10n.Get("absorb_max_stage", "최대 단계"));
            progressFill.fillAmount = info.Required > 0
                ? Mathf.Clamp01((float)info.Progress / info.Required)
                : 1f;
        }
        
        private void ShowEffects(Unit unit)
        {
            for (int i = 0; i < effectRows.Count; i++)
            {
                var effect = (ByproductBuff)i;
                float bonus = unit.GetByproductBonus(effect);
                var row = effectRows[i];
                row.SetActive(bonus > 0f);
                if (bonus <= 0f) continue;

                string label = effect switch
                {
                    ByproductBuff.AttackDamage => L10n.Get("buff_attack_damage", "공격력"),
                    ByproductBuff.AttackRange => L10n.Get("buff_attack_range", "사거리"),
                    ByproductBuff.SkillDamage => L10n.Get("buff_skill_damage", "스킬 피해량"),
                    ByproductBuff.AttackSpeed => L10n.Get("buff_attack_speed", "공격 속도"),
                    _ => effect.ToString()
                };
                var effectLabel = row.GetComponentInChildren<TMP_Text>();
                if (effectLabel != null)
                    effectLabel.SetText($"{label} +{bonus * 100f:0.#}%");
            }
        }

        public void Hide()
        {
            displayedUnit = null;
            _attackRange.Hide();
            popup.SetActive(false);
        }
    }
}
