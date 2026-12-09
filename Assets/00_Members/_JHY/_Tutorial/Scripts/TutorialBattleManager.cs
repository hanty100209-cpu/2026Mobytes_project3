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

        private JJBGameManager gameManager;
        private JJBCombatStateMachine stateMachine;
        private JJBWaveManager waveManager;
        private SpawnManager_HTY spawnManager;
        private JHY_HealthModule towerHealth;

        private TutorialStep currentStep;
        private RectTransform currentTarget;
        private float stepStartTime;
        private bool conditionDone;
        private bool finished;

        private IEnumerator Start()
        {
            LoadManager loader = FindAnyObjectByType<LoadManager>();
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
            gameManager = FindAnyObjectByType<JJBGameManager>();
            stateMachine = FindAnyObjectByType<JJBCombatStateMachine>();
            waveManager = FindAnyObjectByType<JJBWaveManager>();
            spawnManager = FindAnyObjectByType<SpawnManager_HTY>();

            Tower tower = FindAnyObjectByType<Tower>();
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


        private void BeginStep(TutorialStep step)
        {
            currentStep = step;
            conditionDone = false;
            stepStartTime = Time.unscaledTime;

            bool block = step.blockOtherInput || step.condition == TutorialCondition.Tap;
            ui.Show(step.message, step.dimStrength, block);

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

        // 시작 버튼은 JJBWaveManager.StartWave()를 직접 호출하므로 상태머신이 Waving으로 바뀌지 않음.
        // 실제 웨이브 시작 이벤트로 WaveStarted 조건을 완료시킨다.
        private void HandleWaveBeginning()
        {
            if (currentStep != null && currentStep.condition == TutorialCondition.WaveStarted)
                conditionDone = true;
        }

        // 상태머신이 GameWin으로 바뀌지 않으므로, 스테이지 클리어 이벤트로 튜토리얼 완료를 저장한다.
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
