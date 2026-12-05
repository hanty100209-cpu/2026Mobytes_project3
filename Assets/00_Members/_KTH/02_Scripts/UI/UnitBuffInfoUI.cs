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

        public float xOffset;
        public float yOffset;

        public bool isOpen => popup.activeSelf;

        private Camera mainCam;

        public bool ClosedOnPress { get; private set; }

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
            UpdateProgress(unit.BuffInfo);
            ShowEffects(unit.BuffInfo.Effects);
            popup.SetActive(true);
        }
        
        private void UpdateProgress(UnitBuffInfo info)
        {
            unitNameText.SetText(info.UnitName);
            stageText.SetText($"흡수 {info.Stage+1}단계");
            progressText.SetText(info.Required > 0 ? $"{info.Progress} / {info.Required}" : "최대 단계");
            progressFill.fillAmount = Mathf.Clamp01((float)info.Progress / info.Required);
        }
        
        private void ShowEffects(IReadOnlyList<ByproductBuff> effects)
        {
            effectRows.ForEach(r => r.SetActive(false));
            foreach (var e in effects) effectRows[(int)e].SetActive(true);
        }

        public void Hide()
        {
            popup.SetActive(false);
        }
    }
}
