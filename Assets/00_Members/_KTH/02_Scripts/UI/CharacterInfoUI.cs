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
        [Header("Btn Settings")]
        [SerializeField] private Button closeButton;
        [SerializeField] private Button upgradeButton;
        
        [Header("Portrait Settings")]
        [SerializeField] private Image portraitBackground;
        [SerializeField] private Image portraitImage;
        [SerializeField] private Sprite rPortraitBackground;
        [SerializeField] private Sprite srPortraitBackground;
        [SerializeField] private Sprite ssrPortraitBackground;
        
        [Header("Charactor Info Settings")]
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI enhancementStageText;
        [SerializeField] private TextMeshProUGUI rankText;
        [SerializeField] private Image rankImage;
        [SerializeField] private TextMeshProUGUI keywordText;
        [SerializeField] private TextMeshProUGUI damageText;
        [SerializeField] private TextMeshProUGUI attackSpeedText;
        
        [Header("Skill Settings")]
        [SerializeField] private Image skillIcon;
        [SerializeField] private TextMeshProUGUI skillNameText;
        [SerializeField] private TextMeshProUGUI skillDescriptionText;
        
        [Header("Enhancement Settings")]
        [SerializeField] private Image requiredCharacterPortrait;
        [SerializeField] private TextMeshProUGUI requiredCharacterName;
        [SerializeField] private TextMeshProUGUI ownedRequiredText;
        [SerializeField] private GameObject conditionCheck;
        [SerializeField] private CharactorCollector characterCollector;
        [SerializeField] private EnhancementConfirmUI enhancementConfirmUI;

        [SerializeField] private EnhancementResultUI enhancementResultPrefab;
        private EnhancementResultUI enhancementResult;

        private UnitData selectedUnit;
        public UnitData SelectedUnit => selectedUnit;
        private UnitDataListSO selectedUnitList;

        private void Awake()
        {
            closeButton.onClick.AddListener(CloseInfo);
            upgradeButton.onClick.AddListener(OpenEnhancementConfirm);
        }

        private void OnDestroy()
        {
            closeButton.onClick.RemoveListener(CloseInfo);
            upgradeButton.onClick.RemoveListener(OpenEnhancementConfirm);
        }

        public void ShowInfo(UnitDataListSO unitList, UnitData unit, int enhancementStage)
        {
            selectedUnit = unit;
            selectedUnitList = unitList;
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

            UnitLevelStats? stats = unit.Combat?.GetStats(enhancementStage);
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
            if (enhancementResult != null)
                enhancementResult.Close();
        }

        private void BindSkill(UnitCombatData combat)
        {
            skillNameText.SetText(combat?.SkillName ?? "등록된 스킬 없음");
            if (skillDescriptionText != null)
                skillDescriptionText.SetText(combat?.SkillDescription ?? string.Empty);
            skillIcon.sprite = combat?.Skill?.Icon;
            skillIcon.enabled = skillIcon.sprite != null;
        }

        public void SetEnhancementRequirement(UnitData unit, int ownedCount, int requiredCount)
        {
            requiredCharacterPortrait.sprite = unit.Visual?.Icon ?? unit.Visual?.VisualSprite;
            requiredCharacterPortrait.enabled = requiredCharacterPortrait.sprite != null;

            requiredCharacterName.SetText(unit.Name);
            ownedRequiredText.SetText($"{ownedCount} / {requiredCount}");
            conditionCheck.SetActive(ownedCount >= requiredCount);
        }
        
        private void OpenEnhancementConfirm()
        {
            if (enhancementConfirmUI != null && characterCollector != null &&
                characterCollector.CanEnhance(selectedUnit))
                enhancementConfirmUI.Open(ApplyEnhancement);
        }

        private void ApplyEnhancement()
        {
            var unit = selectedUnit;
            var collector = characterCollector;
            
            int previousStage = collector.GetEnhancementStage(unit.ID);
            if (!collector.TryEnhance(unit)) return;
            
            int ownedCount = collector.GetDuplicateCount(unit.ID);
            int requiredCount = collector.GetRequiredDuplicates(unit);
            
            SetEnhancementRequirement(unit, ownedCount, requiredCount);
            int currentStage = collector.GetEnhancementStage(unit.ID);
            ShowInfo(selectedUnitList, unit, currentStage);

            if (enhancementResultPrefab == null)
                return;

            if (enhancementResult == null)
                enhancementResult = Instantiate(enhancementResultPrefab, transform, false);
            enhancementResult.Show(unit, previousStage, currentStage);
        }
    }
}
