using System.Collections;
using System.Collections.Generic;
using _00_Members._JJB.Script;
using _JHY.Scripts;
using _KTH._02_Scripts.Loading;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _00_Members._Tutorial
{
    public class TutorialBattleManager : MonoBehaviour
    {
        [SerializeField] private TutorialUI ui;
        [SerializeField] private List<TutorialStep> steps = new();
        [SerializeField] private List<TutorialStep> mapSkillSteps = new();   
        [SerializeField] private bool invincibleTower = true;   
        [SerializeField] private float tapIgnoreTime = 0.3f;
        [SerializeField] private float byproductWaitTime = 1.5f;      
        [SerializeField] private GameObject[] hideInTutorial;   

        [Header("씬 참조")]
        [SerializeField] private JJBGameManager gameManager;
        [SerializeField] private JJBWaveManager waveManager;
        [SerializeField] private SpawnManager_HTY spawnManager;
        [SerializeField] private Tower tower;

        private JHY_HealthModule towerHealth;

        private TutorialStep currentStep;
        private RectTransform currentTarget;
        private float stepStartTime;
        private bool conditionDone;
        private bool finished;
        private bool isMapSkillPart;
        private bool firstWaveCleared;
        private Button listenedButton;
        private SkillSelectMode_HTY skillSelect;
        private bool fingerHiddenForSkill;
        private float startCameraY;
        private int startAbsorbed;
        private UnitChangeWall_HTY movingUnit;
        private Vector2Int movingUnitStartTile;

        private IEnumerator Start()
        {
            LoadManager loader = LoadManager.Instance;
            if (loader == null || !loader.IsTutorial)
            {
                ui.Hide();
                enabled = false;
                yield break;
            }

            foreach (GameObject obj in hideInTutorial)
                obj.SetActive(false);

            yield return new WaitUntil(() => FindAnyObjectByType<LoadingUI>() == null);

            if (tower != null) towerHealth = tower.HealthCompo;
            skillSelect = FindAnyObjectByType<SkillSelectMode_HTY>();
            Subscribe();

            yield return RunSteps(steps);
            ui.Hide();  

            if (mapSkillSteps.Count > 0)
            {
                yield return new WaitUntil(() => firstWaveCleared || finished);
                isMapSkillPart = true;
                yield return RunSteps(mapSkillSteps);
                ui.Hide();
            }
        }

        private IEnumerator RunSteps(List<TutorialStep> list)
        {
            foreach (TutorialStep step in list)
            {
                if (finished) yield break;

                if (step.condition == TutorialCondition.ByproductAbsorbed && TutorialBattleHelper.FindByproduct() == null)
                {
                    ui.Hide();  
                    yield return new WaitUntil(() => finished || TutorialBattleHelper.FindByproduct() != null);
                    yield return new WaitForSeconds(byproductWaitTime);
                }

                // 맵 스킬 탭과 사용 버튼은 안내가 뜨는 순간부터 첫 클릭을 받는다.
                bool skillButton = isMapSkillPart && (step.condition == TutorialCondition.ButtonClicked || step.pointMapSkillButton);
                bool split = !skillButton && HasMessage(step) && HasPointer(step);
                if (split)
                {
                    yield return ShowMessageOnly(step);
                    if (finished) yield break;
                    if (step.condition == TutorialCondition.CameraScrolled && Touchscreen.current == null)
                        continue;
                }

                BeginStep(step, !split);
                yield return WaitStep(step);
                EndStep(step);
            }
        }

        private void OnDestroy()
        {
            StopListening();
            TouchCameraScroll_HTY.isExternallyLocked = false;
            TutorialEvents.UseFixedCell = false;
            Unsubscribe();
        }

        private void Update()
        {
            if (currentStep == null) return;

            CheckTap();
            CheckHideMessage();
            UpdateFingerDrag();
            UpdateSkillFinger();
            CheckPlayerAction();
        }

        private void Subscribe()
        {
            if (waveManager != null)
            {
                waveManager.WaveBeginning += HandleWaveBeginning;
                waveManager.OnStageCleared += HandleStageCleared;
                waveManager.OnWaveCleared += HandleWaveCleared;
            }
            TutorialEvents.WallPlaced += HandleWallPlaced;
            TutorialEvents.UnitPlaced += HandleUnitPlaced;
            TutorialEvents.MapSkillUsed += HandleMapSkillUsed;
            if (invincibleTower && towerHealth != null) towerHealth.OnDamaged += KeepTowerAlive;
        }

        private void Unsubscribe()
        {
            if (waveManager != null)
            {
                waveManager.WaveBeginning -= HandleWaveBeginning;
                waveManager.OnStageCleared -= HandleStageCleared;
                waveManager.OnWaveCleared -= HandleWaveCleared;
            }
            TutorialEvents.WallPlaced -= HandleWallPlaced;
            TutorialEvents.UnitPlaced -= HandleUnitPlaced;
            TutorialEvents.MapSkillUsed -= HandleMapSkillUsed;
            if (towerHealth != null) towerHealth.OnDamaged -= KeepTowerAlive;
        }


        private string GetMessage(TutorialStep step)
        {
            if (string.IsNullOrEmpty(step.message)) return "";
            string key = isMapSkillPart
                ? $"tutorial_mapskill_{mapSkillSteps.IndexOf(step)}"
                : $"tutorial_battle_{steps.IndexOf(step)}";
            return L10n.Get(key, step.message);
        }

        private bool HasMessage(TutorialStep step) => !string.IsNullOrEmpty(step.message);

        private bool HasPointer(TutorialStep step) =>
            step.sceneTarget != null || step.unitCard != null || step.pointMapSkillButton || step.useFixedCell ||
            IsPlayerAction(step.condition);

        private bool IsPlayerAction(TutorialCondition condition) =>
            condition == TutorialCondition.CameraScrolled ||
            condition == TutorialCondition.ByproductAbsorbed ||
            condition == TutorialCondition.UnitMoved;

        private IEnumerator ShowMessageOnly(TutorialStep step)
        {
            ui.Show(GetMessage(step), step.dimStrength, true);
            if (step.pauseGame) gameManager.SetTutorialPause(true);

            float start = Time.unscaledTime;
            yield return null;
            yield return new WaitUntil(() => finished || IsNewTap(start));

            if (step.pauseGame) gameManager.SetTutorialPause(false);
        }

        private void BeginStep(TutorialStep step, bool showMessage)
        {
            currentStep = step;
            conditionDone = false;
            stepStartTime = Time.unscaledTime;

            bool block = step.blockOtherInput || step.condition == TutorialCondition.Tap;
            ui.Show(showMessage ? GetMessage(step) : "", step.dimStrength, block);

            SetButtons(step, false);
            if (step.pauseGame) gameManager.SetTutorialPause(true);

            currentTarget = step.sceneTarget;
            if (step.unitCard != null) currentTarget = TutorialBattleHelper.FindCard(step.unitCard);
            if (step.pointMapSkillButton) currentTarget = TutorialBattleHelper.FindMapSkillButton();

            if (currentTarget != null)
            {
                ui.Highlight(currentTarget);
                if (!step.useFixedCell) ui.PointAt(currentTarget, step.flipFinger);  
            }

            TutorialEvents.UseFixedCell = step.useFixedCell;
            TutorialEvents.FixedCell = step.fixedCell;
            TouchCameraScroll_HTY.isExternallyLocked = step.useFixedCell;
            if (step.useFixedCell) TutorialBattleHelper.ShowSilhouette(step.silhouette, step.fixedCell);

            if (step.condition == TutorialCondition.ButtonClicked)
                StartListening(currentTarget);

            if (IsPlayerAction(step.condition))
                BeginPlayerAction(step);
        }

        private void BeginPlayerAction(TutorialStep step)
        {
            switch (step.condition)
            {
                case TutorialCondition.CameraScrolled:
                    startCameraY = Camera.main.transform.position.y;
                    ui.SwipeFingerVertical();
                    break;

                case TutorialCondition.ByproductAbsorbed:
                    TouchCameraScroll_HTY.isExternallyLocked = true;
                    startAbsorbed = TutorialBattleHelper.TotalAbsorbed();
                    var pickup = TutorialBattleHelper.FindByproduct();
                    var absorbUnit = TutorialBattleHelper.FindAbsorbUnit();
                    if (pickup != null && absorbUnit != null)
                        ui.DragFingerWorld(pickup.transform.position, absorbUnit.CenterPosition);
                    break;

                case TutorialCondition.UnitMoved:
                    TouchCameraScroll_HTY.isExternallyLocked = true;
                    var moveUnits = TutorialBattleHelper.FindMovableUnits();
                    movingUnit = moveUnits.Count > 0 ? moveUnits[0].GetComponentInChildren<UnitChangeWall_HTY>() : null;
                    if (movingUnit != null) movingUnitStartTile = movingUnit.TilePos;
                    if (moveUnits.Count >= 2)
                        ui.DragFingerWorld(moveUnits[0].CenterPosition, moveUnits[1].CenterPosition);
                    else if (moveUnits.Count == 1)
                        ui.BlinkAtDropPoint(moveUnits[0].CenterPosition);
                    break;
            }
        }

        private void CheckPlayerAction()
        {
            switch (currentStep.condition)
            {
                case TutorialCondition.CameraScrolled:
                    if (Mathf.Abs(Camera.main.transform.position.y - startCameraY) >= currentStep.conditionValue)
                        conditionDone = true;
                    break;

                case TutorialCondition.ByproductAbsorbed:
                    if (TutorialBattleHelper.TotalAbsorbed() > startAbsorbed)
                        conditionDone = true;
                    break;

                case TutorialCondition.UnitMoved:
                    if (movingUnit != null && movingUnit.TilePos != movingUnitStartTile)
                        conditionDone = true;
                    break;
            }
        }

        private IEnumerator WaitStep(TutorialStep step)
        {
            if (step.condition == TutorialCondition.TapOrTimeout)
            {
                int shownFrame = Time.frameCount;
                yield return new WaitUntil(() => finished ||
                    Time.unscaledTime - stepStartTime >= step.conditionValue ||
                    (Time.frameCount > shownFrame && PressedThisFrame()));
                yield break;
            }

            if (step.condition == TutorialCondition.Delay)
            {
                yield return new WaitForSeconds(step.conditionValue);
                yield break;
            }

            yield return new WaitUntil(() => conditionDone || finished);
        }

        private void EndStep(TutorialStep step)
        {
            if (step.pauseGame) gameManager.SetTutorialPause(false);
            SetButtons(step, true);
            StopListening();

            TutorialEvents.UseFixedCell = false;
            TouchCameraScroll_HTY.isExternallyLocked = false;
            TutorialBattleHelper.HideSilhouette(step.silhouette);
            ui.StopFinger();
            ui.Unhighlight();
            currentStep = null;
            fingerHiddenForSkill = false;
        }

        private void SetButtons(TutorialStep step, bool interactable)
        {
            foreach (var button in step.disableButtons)
                button.interactable = interactable;
        }


        private static bool PressedThisFrame() =>
            Mouse.current?.leftButton.wasPressedThisFrame == true ||
            Touchscreen.current?.primaryTouch.press.wasPressedThisFrame == true ||
            Pointer.current?.press.wasPressedThisFrame == true;

        private bool IsNewTap(float since) =>
            Time.unscaledTime - since >= tapIgnoreTime && PressedThisFrame();

        private void CheckTap()
        {
            if (currentStep.condition == TutorialCondition.Tap && IsNewTap(stepStartTime))
                conditionDone = true;
        }

        private void CheckHideMessage()
        {
            if (currentStep.condition != TutorialCondition.Tap && currentStep.condition != TutorialCondition.TapOrTimeout && ui.IsMessageShown && IsNewTap(stepStartTime))
                ui.HideMessage();
        }

        private void UpdateSkillFinger()
        {
            if (!currentStep.pointMapSkillButton || skillSelect == null || currentTarget == null) return;

            bool selecting = skillSelect.IsSelecting;
            if (selecting && !fingerHiddenForSkill)
            {
                ui.HideMessage();
                ui.StopFinger();
                ui.Unhighlight();
                fingerHiddenForSkill = true;
            }
            else if (!selecting && fingerHiddenForSkill)
            {
                ui.Highlight(currentTarget);
                ui.PointAt(currentTarget, currentStep.flipFinger);
                fingerHiddenForSkill = false;
            }
        }

        private void UpdateFingerDrag()
        {
            if (!currentStep.useFixedCell || currentStep.unitCard == null || currentTarget == null) return;

            Vector3 dropPoint = TutorialBattleHelper.GetCellCenter(currentStep.fixedCell);
            bool pressing = spawnManager._currentUnit == currentStep.unitCard;

            if (pressing)
                ui.BlinkAtDropPoint(dropPoint);
            else
                ui.DragFinger(currentTarget, dropPoint);
        }

        private void CompleteIf(TutorialCondition condition)
        {
            if (currentStep != null && currentStep.condition == condition)
                conditionDone = true;
        }

        private void HandleWallPlaced() => CompleteIf(TutorialCondition.WallPlaced);
        private void HandleUnitPlaced() => CompleteIf(TutorialCondition.UnitPlaced);
        private void HandleWaveBeginning() => CompleteIf(TutorialCondition.WaveStarted);
        private void HandleMapSkillUsed() => CompleteIf(TutorialCondition.MapSkillUsed);
        private void OnTargetClicked() => CompleteIf(TutorialCondition.ButtonClicked);

        private void HandleStageCleared(int stageNumber)
        {
            if (!finished) FinishTutorial();
        }

        private void HandleWaveCleared(int stageNumber, int waveNumber)
        {
            firstWaveCleared = true;
        }

        private void FinishTutorial()
        {
            finished = true;
            TutorialProgress.Complete(TutorialStage.Battle);

            StopListening();

            gameManager.SetTutorialPause(false);
            TutorialEvents.UseFixedCell = false;
            TouchCameraScroll_HTY.isExternallyLocked = false;
            if (currentStep != null) TutorialBattleHelper.HideSilhouette(currentStep.silhouette);
            ui.Hide();
        }

        private void StartListening(RectTransform target)
        {
            if (target == null) return;
            listenedButton = target.GetComponent<Button>();
            if (listenedButton != null) listenedButton.onClick.AddListener(OnTargetClicked);
        }

        private void StopListening()
        {
            if (listenedButton != null) listenedButton.onClick.RemoveListener(OnTargetClicked);
            listenedButton = null;
        }

        private void KeepTowerAlive()
        {
            if (towerHealth.Health <= 0)
                towerHealth.Health = 1;
        }
    }
}
