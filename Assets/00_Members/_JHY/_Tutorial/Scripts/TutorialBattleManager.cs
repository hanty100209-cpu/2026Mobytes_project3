using System.Collections;
using System.Collections.Generic;
using _00_Members._JJB.Script;
using _JHY.Scripts;
using _KTH._02_Scripts.Loading;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _00_Members._Tutorial
{
    public class TutorialBattleManager : MonoBehaviour
    {
        [SerializeField] private TutorialUI ui;
        [SerializeField] private List<TutorialStep> steps = new();
        [SerializeField] private bool invincibleTower = true;   
        [SerializeField] private float tapIgnoreTime = 0.3f;    
        [SerializeField] private GameObject[] hideInTutorial;   

        [Header("씬 참조")]
        [SerializeField] private JJBGameManager gameManager;
        [SerializeField] private JJBCombatStateMachine stateMachine;
        [SerializeField] private JJBWaveManager waveManager;
        [SerializeField] private SpawnManager_HTY spawnManager;
        [SerializeField] private Tower tower;

        private JHY_HealthModule towerHealth;

        private TutorialStep currentStep;
        private RectTransform currentTarget;
        private float stepStartTime;
        private bool conditionDone;
        private bool finished;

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

            FindGameObjects();
            Subscribe();

            foreach (TutorialStep step in steps)
            {
                if (finished) break;

                BeginStep(step);
                yield return WaitStep(step);
                EndStep(step);
            }

            ui.Hide();
        }

        private void OnDestroy()
        {
            TouchCameraScroll_HTY.isExternallyLocked = false;
            TutorialEvents.UseFixedCell = false;
            Unsubscribe();
        }

        private void Update()
        {
            if (currentStep == null) return;

            CheckTap();
            UpdateFingerDrag();
        }

        private void FindGameObjects()
        {
            if (tower != null) towerHealth = tower.HealthCompo;
        }

        private void Subscribe()
        {
            stateMachine.OnStateChanged += HandleStateChanged;
            if (waveManager != null) waveManager.WaveBeginning += HandleWaveBeginning;
            if (waveManager != null) waveManager.OnStageCleared += HandleStageCleared;
            TutorialEvents.WallPlaced += HandleWallPlaced;
            TutorialEvents.UnitPlaced += HandleUnitPlaced;
            if (invincibleTower && towerHealth != null) towerHealth.OnDamaged += KeepTowerAlive;
        }

        private void Unsubscribe()
        {
            if (stateMachine != null) stateMachine.OnStateChanged -= HandleStateChanged;
            if (waveManager != null) waveManager.WaveBeginning -= HandleWaveBeginning;
            if (waveManager != null) waveManager.OnStageCleared -= HandleStageCleared;
            TutorialEvents.WallPlaced -= HandleWallPlaced;
            TutorialEvents.UnitPlaced -= HandleUnitPlaced;
            if (towerHealth != null) towerHealth.OnDamaged -= KeepTowerAlive;
        }


        // 다국어: UI 테이블의 "tutorial_battle_단계번호" 키를 찾고, 없으면 Inspector에 적힌 한국어를 쓴다
        // (단계 순서를 바꾸면 시트의 키 번호도 같이 바꿔야 함)
        private string GetMessage(TutorialStep step)
        {
            if (string.IsNullOrEmpty(step.message)) return "";
            return L10n.Get($"tutorial_battle_{steps.IndexOf(step)}", step.message);
        }

        private void BeginStep(TutorialStep step)
        {
            currentStep = step;
            conditionDone = false;
            stepStartTime = Time.unscaledTime;

            bool block = step.blockOtherInput || step.condition == TutorialCondition.Tap;
            ui.Show(GetMessage(step), step.dimStrength, block);

            SetButtons(step, false);
            if (step.pauseGame) gameManager.SetTutorialPause(true);

            currentTarget = step.sceneTarget;
            if (step.unitCard != null) currentTarget = FindCard(step);

            if (currentTarget != null)
            {
                ui.Highlight(currentTarget);
                if (!step.useFixedCell) ui.PointAt(currentTarget, step.flipFinger);  
            }

            TutorialEvents.UseFixedCell = step.useFixedCell;
            TutorialEvents.FixedCell = step.fixedCell;
            // 벽/유닛 배치 단계에서는 카메라 스크롤을 막음 (손가락은 화면 좌표, 실루엣은 월드 좌표라 스크롤하면 어긋남)
            TouchCameraScroll_HTY.isExternallyLocked = step.useFixedCell;
            if (step.useFixedCell) ShowSilhouette(step);
        }

        private IEnumerator WaitStep(TutorialStep step)
        {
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

            TutorialEvents.UseFixedCell = false;
            TouchCameraScroll_HTY.isExternallyLocked = false;
            HideSilhouette(step);
            ui.StopFinger();
            ui.Unhighlight();
            currentStep = null;
        }

        private void SetButtons(TutorialStep step, bool interactable)
        {
            foreach (var button in step.disableButtons)
                button.interactable = interactable;
        }


        private void CheckTap()
        {
            if (currentStep.condition != TutorialCondition.Tap) return;
            if (Time.unscaledTime - stepStartTime < tapIgnoreTime) return;

            if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
                conditionDone = true;
        }

        private void UpdateFingerDrag()
        {
            if (!currentStep.useFixedCell || currentStep.unitCard == null || currentTarget == null) return;

            Vector3 dropPoint = GetCellCenter(currentStep.fixedCell);
            bool pressing = spawnManager._currentUnit == currentStep.unitCard;

            if (pressing)
                ui.BlinkAtDropPoint(dropPoint);
            else
                ui.DragFinger(currentTarget, dropPoint);
        }

        private RectTransform FindCard(TutorialStep step)
        {
            RectTransform result = null;

            foreach (UnitSpawn_HTY card in FindObjectsByType<UnitSpawn_HTY>(FindObjectsSortMode.None))
            {
                if (card._currentUnit != step.unitCard) continue;

                RectTransform rect = (RectTransform)card.transform;
                if (result == null || rect.position.x < result.position.x)
                    result = rect;
            }
            return result;
        }


        private void ShowSilhouette(TutorialStep step)
        {
            if (step.silhouette == null) return;

            step.silhouette.transform.position = GetCellCenter(step.fixedCell);
            step.silhouette.SetActive(true);

            foreach (SpriteRenderer sprite in step.silhouette.GetComponentsInChildren<SpriteRenderer>())
                sprite.DOFade(0.2f, 0.6f).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
        }

        private void HideSilhouette(TutorialStep step)
        {
            if (step.silhouette == null) return;

            foreach (SpriteRenderer sprite in step.silhouette.GetComponentsInChildren<SpriteRenderer>())
                sprite.DOKill();
            step.silhouette.SetActive(false);
        }

        private Vector3 GetCellCenter(Vector2Int cell)
        {
            Vector3 center = TileMap_HTY.Instance.CellToWord(cell);
            return new Vector3(center.x + 0.5f, center.y + 0.5f, 0f);
        }


        private void HandleWallPlaced()
        {
            if (currentStep != null && currentStep.condition == TutorialCondition.WallPlaced)
                conditionDone = true;
        }

        private void HandleUnitPlaced()
        {
            if (currentStep != null && currentStep.condition == TutorialCondition.UnitPlaced)
                conditionDone = true;
        }

        private void HandleWaveBeginning()
        {
            if (currentStep != null && currentStep.condition == TutorialCondition.WaveStarted)
                conditionDone = true;
        }

        private void HandleStageCleared(int stageNumber)
        {
            if (!finished) FinishTutorial();
        }

        private void HandleStateChanged(JJBCombatState state)
        {
            if (state == JJBCombatState.Waving && currentStep != null &&
                currentStep.condition == TutorialCondition.WaveStarted)
                conditionDone = true;

            if (state == JJBCombatState.GameWin && !finished)
                FinishTutorial();
        }

        private void FinishTutorial()
        {
            finished = true;
            TutorialProgress.Complete(TutorialStage.Battle);

            gameManager.SetTutorialPause(false);
            TutorialEvents.UseFixedCell = false;
            TouchCameraScroll_HTY.isExternallyLocked = false;
            if (currentStep != null) HideSilhouette(currentStep);
            ui.Hide();
        }

        private void KeepTowerAlive()
        {
            if (towerHealth.Health <= 0)
                towerHealth.Health = 1;
        }
    }
}
