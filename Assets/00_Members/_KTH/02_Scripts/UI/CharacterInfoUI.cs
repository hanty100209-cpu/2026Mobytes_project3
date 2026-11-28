using _00_Members._KTH._02_Scripts.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnitData = _00_Members._KTH._02_Scripts.Data.UnitDataSO;

namespace _00_Members._KTH._02_Scripts.UI
{
    // AI 사용 부분
    // 사용한 이유
    // 1. 계속되는 반복 작업을 진행 중이었기에 AI한테 제가 했던 방식을 그대로 알려줘 그 방식대로 작업해달라고 함
    // 2. 정확성 (덕분에 디버깅 시간과 작업 시간이 크게 줄어든다.)
    // 3. AI를 사용하더라도 충분히 내용을 이해할 수 있는 범위이기 때문이다.
    public sealed class CharacterInfoUI : MonoBehaviour
    {
        [SerializeField] private Button closeButton;
        [SerializeField] private Button upgradeButton;
        [SerializeField] private Image portraitBackground;
        [SerializeField] private Sprite rPortraitBackground;
        [SerializeField] private Sprite srPortraitBackground;
        [SerializeField] private Sprite ssrPortraitBackground;
        [SerializeField] private Image portraitImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI enhancementStageText;
        [SerializeField] private TextMeshProUGUI rankText;
        [SerializeField] private Image rankImage;
        [SerializeField] private TextMeshProUGUI keywordText;
        [SerializeField] private TextMeshProUGUI damageText;
        [SerializeField] private TextMeshProUGUI attackSpeedText;
        [SerializeField] private Image skillIcon;
        [SerializeField] private TextMeshProUGUI skillNameText;
        [SerializeField] private TextMeshProUGUI skillDescriptionText;

        private UnitData selectedUnit;
        public UnitData SelectedUnit => selectedUnit;

        private void Awake()
        {
            closeButton.onClick.AddListener(CloseInfo);
            upgradeButton.onClick.AddListener(LogUpgrade);
        }

        private void OnDestroy()
        {
            closeButton.onClick.RemoveListener(CloseInfo);
            upgradeButton.onClick.RemoveListener(LogUpgrade);
        }

        public void ShowInfo(UnitDataListSO unitList, UnitData unit, int enhancementStage)
        {
            selectedUnit = unit;
            portraitBackground.sprite = unit.Rank switch
            {
                UnitRank.SR => srPortraitBackground,
                UnitRank.SSR => ssrPortraitBackground,
                _ => rPortraitBackground
            };
            Sprite portrait = unit.Visual?.Icon;
            portraitImage.sprite = portrait;
            portraitImage.enabled = portrait != null;
            nameText.SetText(string.IsNullOrWhiteSpace(unit.Name) ? unit.name : unit.Name);
            enhancementStageText.SetText("+{0}", enhancementStage);
            rankText.SetText(unit.Rank.ToString());

            rankImage.sprite = unitList.UnitFrame(unit);
            keywordText.SetText(unitList.UnitPosition(unit));

            UnitLevelStats? stats = unit.Combat?.GetStats(unit.CurrentLevel);
            damageText.SetText(stats.HasValue ? stats.Value.damage.ToString("N0") : "—");
            attackSpeedText.SetText(stats.HasValue && stats.Value.cooldown > 0f
                ? $"{1f / stats.Value.cooldown:0.##}"
                : "—");
            BindSkill(unit.Combat);
            if (TryGetComponent(out CharacterDetailExtras extras))
                extras.Bind(stats, unit.Enhancement, enhancementStage, unit.Combat);

            Panels panels = GetComponentInParent<Panels>(true);
            if (panels != null)
                panels.Open((int)PopupType.CharacterInfo);
            else
                gameObject.SetActive(true);
        }

        public void CloseInfo()
        {
            selectedUnit = null;
            Panels panels = GetComponentInParent<Panels>(true);
            if (panels != null)
                panels.Close(gameObject);
            else
                gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            selectedUnit = null;
        }

        private void BindSkill(UnitCombatData combat)
        {
            skillNameText.SetText(combat?.SkillName ?? "등록된 스킬 없음");
            if (skillDescriptionText != null)
            {
                skillDescriptionText.SetText(combat?.SkillDescription ?? string.Empty);
                skillDescriptionText.gameObject.SetActive(!TryGetComponent<CharacterDetailExtras>(out _));
            }
            skillIcon.sprite = combat?.Skill?.Icon;
            skillIcon.enabled = skillIcon.sprite != null;
        }

        private void LogUpgrade()
        {
            if (selectedUnit != null)
                Debug.Log($"[캐릭터 강화 테스트] {selectedUnit.ID} {nameText.text}", this);
        }
    }
}
