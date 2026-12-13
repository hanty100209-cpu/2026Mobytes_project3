using _00_Members._JCY.Save;
using _00_Members._JJB.Script.Wave;
using _KTH._02_Scripts;
using _KTH._02_Scripts.Deck;
using _KTH._02_Scripts.Loading;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace _00_Members._KTH._02_Scripts.UI
{
    public class StageUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI stageNameText;
        [SerializeField] private Image stagePreview;
        [SerializeField] private Panels panels;
        [SerializeField] private DeckUI deckUI;
        [SerializeField] private GameObject lockedNotice;
        [SerializeField] private Button battleButton;
        [SerializeField] private BattleResumePopup resumePopup;
        [SerializeField] private RectTransform previousArrow;
        [SerializeField] private RectTransform nextArrow;

        private SaveManager saveManager;

        private int selectedStage = 1;
        private Vector2 previewOrigin;
        private Tween slide;

        private void Awake()
        {
            previewOrigin = stagePreview.rectTransform.anchoredPosition;
            if (lockedNotice == null)
            {
                var prefab = Resources.Load<GameObject>("UI/LockedStageNotice");
                if (prefab != null)
                    lockedNotice = Instantiate(prefab, stagePreview.rectTransform, false);
            }

            if (battleButton != null) return;

            var canvas = GetComponentInParent<Canvas>()?.rootCanvas;
            if (canvas == null) return;

            foreach (var button in canvas.GetComponentsInChildren<Button>(true))
            {
                for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
                {
                    if (button.onClick.GetPersistentTarget(i) != this ||
                        button.onClick.GetPersistentMethodName(i) != nameof(StartBattle))
                        continue;

                    battleButton = button;
                    return;
                }
            }
        }

        private void OnEnable()
        {
            saveManager = SaveManager.Instance;
            saveManager.CurrentDataChanged += RefreshLock;
            LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
            RefreshLock();
        }

        private void OnDisable()
        {
            slide?.Kill();
            stagePreview.rectTransform.anchoredPosition = previewOrigin;
            if (saveManager != null)
                saveManager.CurrentDataChanged -= RefreshLock;
            LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
        }

        // 언어가 바뀌면 현재 스테이지 이름을 새 언어로 다시 표시
        private void OnLocaleChanged(Locale _) => SelectStage(selectedStage);

        private void Start()
        {
            SelectStage(1);
        }

        public void SelectStage(int stageNumber)
        {
            var stages = LoadManager.Instance.StageList.stageList;
            if (stageNumber < 1 || stageNumber > stages.Count)
                return;

            var stage = stages[stageNumber - 1];
            int direction = System.Math.Sign(stageNumber - selectedStage);
            selectedStage = stageNumber;
            if (previousArrow != null) previousArrow.gameObject.SetActive(stageNumber > 1);
            if (nextArrow != null) nextArrow.gameObject.SetActive(stageNumber < stages.Count);
            bool isInfinite = stage.waveList is { Count: > 0 } && stage.waveList[0] is JJBInfiniteWave;
            string stageLabel = isInfinite ? "∞" : stage.stageNum.ToString();
            stageNameText.SetText(L10n.Get("stage_name", "스테이지 {0}", stageLabel));
            stagePreview.sprite = stage.previewSprite;
            RefreshLock();

            if (direction == 0 || !isActiveAndEnabled) return;
            slide?.Kill();
            var preview = stagePreview.rectTransform;
            preview.anchoredPosition = previewOrigin + Vector2.right * (direction * preview.rect.width * 0.055f);
            slide = preview.DOAnchorPos(previewOrigin, 0.3f).SetEase(Ease.InOutSine).SetUpdate(true);
        }

        public void PreviousStage() => SelectStage(selectedStage - 1);
        public void NextStage() => SelectStage(selectedStage + 1);

        internal void RefreshLock()
        {
            bool locked = !LoadManager.Instance.IsStageUnlocked(selectedStage);
            if (lockedNotice != null)
                lockedNotice.SetActive(locked);
            if (battleButton != null)
                battleButton.interactable = !locked;
            stagePreview.color = locked ? new Color(0.64f, 0.7f, 0.78f) : Color.white;
        }

        public void StartBattle()
        {
            var loadManager = LoadManager.Instance;
            var stages = loadManager.StageList.stageList;
            if (selectedStage < 1 || selectedStage > stages.Count)
                return;

            if (!loadManager.IsStageUnlocked(selectedStage))
            {
                RefreshLock();
                return;
            }

            if (!deckUI.SyncFormation())
            {
                panels.Open((int)PopupType.EmptyFormation);
                return;
            }

            int stage = selectedStage;
            var record = BattleResume.Supports(stages[stage - 1]) ? BattleResume.Get(stage) : null;
            if (resumePopup == null && panels != null)
                resumePopup = panels.GetComponentInChildren<BattleResumePopup>(true);   // 비워두면 Panels 아래에서 찾기
            if (record != null)
            {
                if (resumePopup == null)
                {
                    Debug.LogError("이어하기 팝업이 연결되지 않았습니다.", this);
                    return;
                }
                resumePopup.Show(panels,
                    () => loadManager.LoadStage(stage, true),   // 네: 이어하기
                    () => loadManager.LoadStage(stage));        // 아니요: 기록 지우고 처음부터
                return;
            }

            loadManager.LoadStage(stage);
        }
    }
}
