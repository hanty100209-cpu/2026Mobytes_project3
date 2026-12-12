using _00_Members._KTH._02_Scripts.Data;
using Coffee.UIExtensions;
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

        [SerializeField] private UIParticle enhancementParticles;
        [SerializeField] private ParticleSystem enhancementBeam;
        [SerializeField] private ParticleSystem enhancementSparks;
        [SerializeField] private ParticleSystem enhancementStars;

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
            if (selectedUnit != unit) enhancementParticles?.Clear();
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
            nameText.SetText(unit.LocalizedName);
            enhancementStageText.SetText("+{0}", enhancementStage);
            rankText.SetText(unit.Rank.ToString());

            rankImage.sprite = unitList.UnitFrame(unit);
            keywordText.SetText(unitList.UnitPosition(unit));

            UnitLevelStats? stats = unit.Combat?.GetStats(enhancementStage);
            damageText.SetText(stats.HasValue ? stats.Value.damage.ToString("N0") : "—");
            attackSpeedText.SetText(stats.HasValue && stats.Value.cooldown > 0f
                ? $"{1f / stats.Value.cooldown:0.##}"
                : "—");
            BindSkill(unit);
            if (TryGetComponent(out CharacterDetailExtras extras))
                extras.Bind(stats, unit.Enhancement, enhancementStage);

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
            {
                if (enhancementConfirmUI != null) enhancementConfirmUI.Close();
                panels.Close(gameObject);
            }
            else
                gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            selectedUnit = null;
            enhancementParticles?.Clear();
        }

        private void BindSkill(UnitData unit)
        {
            UnitCombatData combat = unit.Combat;
            skillNameText.SetText(unit.LocalizedSkillName ?? L10n.Get("no_skill", "등록된 스킬 없음"));
            if (skillDescriptionText != null)
                skillDescriptionText.SetText(unit.LocalizedSkillDescription ?? string.Empty);
            skillIcon.sprite = combat?.Skill?.Icon;
            skillIcon.enabled = skillIcon.sprite != null;
        }

        public void SetEnhancementRequirement(UnitData unit, int ownedCount, int requiredCount)
        {
            requiredCharacterPortrait.sprite = unit.Visual?.Icon ?? unit.Visual?.VisualSprite;
            requiredCharacterPortrait.enabled = requiredCharacterPortrait.sprite != null;

            requiredCharacterName.SetText(unit.LocalizedName);
            ownedRequiredText.SetText($"{ownedCount} / {requiredCount}");
            conditionCheck.SetActive(ownedCount >= requiredCount);
            upgradeButton.interactable = characterCollector != null && characterCollector.CanEnhance(unit);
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
            if (unit == null || collector == null || !collector.TryEnhance(unit)) return;
            
            int ownedCount = collector.GetDuplicateCount(unit.ID);
            
            SetEnhancementRequirement(unit, ownedCount, CharactorCollector.RequiredDuplicates);
            int currentStage = collector.GetEnhancementStage(unit.ID);
            ShowInfo(selectedUnitList, unit, currentStage);

            PlayEnhancementParticles(unit.Rank);
            Vibration_JCY.Vibrate(150); // 강화 성공 진동
            if (TryGetComponent(out CharacterDetailExtras extras))
                extras.PlayEnhancementUnlock(currentStage, GetEnhancementTint(unit.Rank));
        }

        private static Color GetEnhancementTint(UnitRank rank) => rank switch
        {
            UnitRank.SR => new Color32(174, 72, 255, 255),
            UnitRank.SSR => new Color32(255, 191, 39, 255),
            _ => new Color32(45, 151, 255, 255)
        };

        private void PlayEnhancementParticles(UnitRank rank)
        {
            if (enhancementParticles == null || enhancementBeam == null || enhancementStars == null) return;

            Color tint = GetEnhancementTint(rank);
            float beamOpacity = 0.77f;
            int sparkCount = 10;
            int starCount = 12;
            if (rank == UnitRank.SR)
            {
                beamOpacity = 0.89f;
                sparkCount = 15;
                starCount = 18;
            }
            else if (rank == UnitRank.SSR)
            {
                beamOpacity = 1f;
                sparkCount = 22;
                starCount = 24;
            }

            Color beamTint = Color.Lerp(tint, Color.white, 0.16f);
            beamTint.a = beamOpacity;
            enhancementParticles.Resume();
            EmitEnhancementParticles(enhancementBeam, beamTint, 1, false);
            EmitEnhancementParticles(enhancementSparks, Color.Lerp(tint, Color.white, 0.24f), sparkCount, true);
            EmitEnhancementParticles(enhancementStars, Color.Lerp(tint, Color.white, 0.12f), starCount, true);
        }

        private static void EmitEnhancementParticles(ParticleSystem system, Color color, int count, bool useShape)
        {
            if (system == null) return;
            if (system.isStopped) system.Play(false);
            system.Emit(new ParticleSystem.EmitParams
            {
                startColor = color,
                applyShapeToPosition = useShape
            }, count);
            system.Pause(false);
        }
    }
}
