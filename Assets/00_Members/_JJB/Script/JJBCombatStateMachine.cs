using System;
using UnityEngine;

namespace _JJB.Script
{
    public class JJBCombatStateMachine : MonoBehaviour
    {
        // 동작 이벤트 
        public event Action<bool> OnSelectEvent;
        public event Action<bool> OnWavingEvent;
        
        public JJBCombatState State { get; private set; }
        public event Action<JJBCombatState> OnStateChanged;

        private JJBWaveManager waveManager;
        private JJBEnemySpawner enemySpawner;
        private bool hasStarted;

        private void Awake()
        {
            enemySpawner = GetComponent<JJBEnemySpawner>();
            waveManager = GetComponent<JJBWaveManager>();
        }

        private void Start()
        {
            hasStarted = true;
            ChangeState(JJBCombatState.GameStart);
        }
        
        private void OnEnable()
        {
            waveManager.WaveCompleted += Waving;
            OnStateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            waveManager.WaveCompleted -= Waving;
            OnStateChanged -= HandleStateChanged;
        }

        private void HandleStateChanged(JJBCombatState state)
        {
            if (state == JJBCombatState.Waving)
            {
                waveManager.StartWave();
                enemySpawner.SpawnEnemies();
            }
        }
        
        //주석 달아놓은거는 현재 상태이고 기능에다가 메서드 연결만 해주면 됌
        //게임 시작
        public void GameStart()
        {
            if (!hasStarted || State != JJBCombatState.GameStart)
                return;

            ChangeState(JJBCombatState.Selection);
        }
        
        //캐릭터 선택
        public void Selection()
        {
            if (!hasStarted || State != JJBCombatState.Selection)
                return;
            
            ChangeState(JJBCombatState.Waving);
            OnSelectEvent?.Invoke(true);
        }
        
        // 웨이브 진행
        public void Waving(bool isLastWave)
        {
            if (!hasStarted || State != JJBCombatState.Waving)
                return;

            ChangeState(JJBCombatState.WaveEnd);

            if (State != JJBCombatState.WaveEnd)
                return;

            if (isLastWave)
            {
                ChangeState(JJBCombatState.GameWin);
            }
            OnWavingEvent?.Invoke(true);
        }
        
        //타워 터질 때
        public void LoseGame()
        {
            if (!hasStarted || State == JJBCombatState.GameWin || State == JJBCombatState.GameLose)
                return;

            ChangeState(JJBCombatState.GameLose);
        }
        
        //재시작
        public void RestartGame()
        {
            if (!hasStarted)
                return;

            if (State != JJBCombatState.GameWin && State != JJBCombatState.GameLose)
                return;
            
            ChangeState(JJBCombatState.GameStart);
        }

        private void ChangeState(JJBCombatState state)
        {
            State = state;
            OnStateChanged?.Invoke(state);
        }
    }
}