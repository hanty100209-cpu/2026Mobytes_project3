using System;
using System.Collections;
using System.Collections.Generic;
using _00_Members._JCY._01._Script.Gacha;
using _00_Members._KTH._02_Scripts.UI;
using _KTH._02_Scripts.Deck;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace _00_Members._Tutorial
{
    public enum MainCondition
    {
        Tap,         
        ButtonClicked,
        GachaFinished  
    }

    [Serializable]
    public class MainStep
    {
        public string memo;
        [TextArea(2, 4)] public string message;
        public TutorialStage stage = TutorialStage.Gacha;   
        public bool completesStage;                      

        [Header("완료 조건")]
        public MainCondition condition;

        [Header("가리킬 대상")]
        public RectTransform target;                     
        public bool useOwnedCharacterCard;                 
        public bool skipIfHidden;                           

        [Header("연출")]
        [Range(0f, 1f)] public float dimStrength = 0.6f;
        public bool blockOtherInput = true;
        public bool flipFinger;
    }

    public class TutorialMainManager : MonoBehaviour
    {
        [SerializeField] private TutorialUI ui;
        [SerializeField] private List<MainStep> steps = new();
        [SerializeField] private float targetWaitTime = 5f;   
        [SerializeField] private float optionalTargetWaitTime = 0.5f;
        [SerializeField] private float tapIgnoreTime = 0.3f;

        [Header("튜토리얼 종료 후 닉네임 입력")]
        [SerializeField] private Panels panels;                       
        [SerializeField] private HorizontalScrollSnap mainScrollSnap; 
        [SerializeField, TextArea(2, 4)] private string nickNameMessage = "너의 멋진 이름을 입력해줘!!";
        [Range(0f, 1f)] [SerializeField] private float nickNameDim = 0.6f;
        [SerializeField] private float pageMoveWait = 0.4f;

        [Header("씬 참조")]
        [SerializeField] private GachaManager_JCY gacha;
        [SerializeField] private DeckUI deck;         

        private MainStep currentStep;
        private Button listenedButton;
        private float stepStartTime;
        private bool conditionDone;

        private IEnumerator Start()
        {
            yield return null;

            TutorialStage current = TutorialProgress.Current;
            if (current == TutorialStage.Battle || current == TutorialStage.Done)
            {
                ui.Hide();
                enabled = false;
                yield break;
            }

            TutorialEvents.FreeGacha = current == TutorialStage.Gacha;

            foreach (MainStep step in steps)
            {
                if (step.stage < TutorialProgress.Current) continue;

                yield return RunStep(step);

                if (step.completesStage)
                    TutorialProgress.Complete(step.stage);
            }

            TutorialEvents.FreeGacha = false;
            ui.Hide();

            if (TutorialProgress.Current == TutorialStage.Done)
                yield return AskNickName();
        }

        private IEnumerator AskNickName()
        {
            if (mainScrollSnap != null)
            {
                mainScrollSnap.GoToScreen(mainScrollSnap.StartingScreen);
                yield return new WaitForSecondsRealtime(pageMoveWait);
            }

            MainStep guide = new MainStep
            {
                memo = "닉네임 안내",
                message = L10n.Get("tutorial_nickname", nickNameMessage),
                condition = MainCondition.Tap,
                dimStrength = nickNameDim,
                blockOtherInput = true
            };
            yield return RunStep(guide);

            if (panels != null)
                panels.Open((int)PopupType.FistNickName);
            else
                Debug.LogWarning("[Tutorial] Panels를 찾지 못해 닉네임 팝업을 열지 못함");
        }

        private void OnDestroy()
        {
            TutorialEvents.FreeGacha = false;
            StopListening();
        }

        private void Update()
        {
            if (currentStep != null && currentStep.condition == MainCondition.Tap && IsNewTap(stepStartTime))
                conditionDone = true;
        }

        // since 이후 tapIgnoreTime이 지났고, 이번 프레임에 화면을 눌렀는지
        private bool IsNewTap(float since)
        {
            return Time.unscaledTime - since >= tapIgnoreTime &&
                   Pointer.current != null && Pointer.current.press.wasPressedThisFrame;
        }


        private IEnumerator RunStep(MainStep step)
        {
            RectTransform target = GetTarget(step);
            float waitTime = step.skipIfHidden ? optionalTargetWaitTime : targetWaitTime;
            float endTime = Time.unscaledTime + waitTime;
            while (NeedsTarget(step) && !IsVisible(target) && Time.unscaledTime < endTime)
            {
                yield return null;
                target = GetTarget(step);
            }

            if (NeedsTarget(step) && !IsVisible(target))
            {
                if (!step.skipIfHidden)
                    Debug.LogWarning($"[Tutorial] '{step.memo}' 대상이 나타나지 않아 건너뜀");
                yield break;
            }

            bool split = !string.IsNullOrEmpty(step.message) && target != null;
            if (split)
                yield return ShowMessageOnly(step);

            BeginStep(step, target, !split);
            yield return WaitStep(step);
            EndStep();
        }

        private IEnumerator ShowMessageOnly(MainStep step)
        {
            ui.Show(GetMessage(step), step.dimStrength, true);

            float start = Time.unscaledTime;
            yield return null;
            yield return new WaitUntil(() => IsNewTap(start));
        }

        private void BeginStep(MainStep step, RectTransform target, bool showMessage = true)
        {
            currentStep = step;
            conditionDone = false;
            stepStartTime = Time.unscaledTime;

            bool block = step.blockOtherInput || step.condition == MainCondition.Tap;
            ui.Show(showMessage ? GetMessage(step) : "", step.dimStrength, block);

            if (target != null)
            {
                ui.Highlight(target);
                ui.PointAt(target, step.flipFinger);
            }

            if (step.condition == MainCondition.ButtonClicked)
                StartListening(target);
        }

        private string GetMessage(MainStep step)
        {
            if (string.IsNullOrEmpty(step.message)) return "";
            int index = steps.IndexOf(step);
            return index < 0 ? step.message : L10n.Get($"tutorial_main_{index}", step.message);
        }

        private IEnumerator WaitStep(MainStep step)
        {
            if (step.condition == MainCondition.GachaFinished)
            {
                yield return new WaitUntil(() => gacha.IsDrawing);
                yield return new WaitUntil(() => !gacha.IsDrawing);
                yield break;
            }

            yield return new WaitUntil(() => conditionDone);
        }

        private void EndStep()
        {
            StopListening();
            ui.Hide();   
            currentStep = null;
        }


        private bool NeedsTarget(MainStep step)
        {
            return step.target != null || step.useOwnedCharacterCard;
        }

        private RectTransform GetTarget(MainStep step)
        {
            if (step.useOwnedCharacterCard) return FindOwnedCharacterCard();
            return step.target;
        }

        private bool IsVisible(RectTransform target)
        {
            return target != null && target.gameObject.activeInHierarchy;
        }

        private RectTransform FindOwnedCharacterCard()
        {
            foreach (CharacterCardUI card in FindObjectsByType<CharacterCardUI>(FindObjectsSortMode.None))
            {
                bool owned = card.GetComponent<Button>().interactable;   
                if (!owned || card.unit == null || !card.unit.IsUnit) continue;
                if (deck.IsUnitInDeck(card.unit)) continue;

                return (RectTransform)card.transform;
            }
            return null;
        }

        private void StartListening(RectTransform target)
        {
            listenedButton = target.GetComponent<Button>();
            listenedButton.onClick.AddListener(OnTargetClicked);
        }

        private void StopListening()
        {
            if (listenedButton != null)
                listenedButton.onClick.RemoveListener(OnTargetClicked);
            listenedButton = null;
        }

        private void OnTargetClicked()
        {
            conditionDone = true;
        }
    }
}
