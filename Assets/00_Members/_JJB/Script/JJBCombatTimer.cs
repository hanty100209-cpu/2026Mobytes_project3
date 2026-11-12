using System;
using System.Collections;
using UnityEngine;

namespace _JJB.Script
{
    public class JJBCombatTimer : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float gameStartDuration = 1f;
        [SerializeField, Min(0f)] private float selectionDuration = 5f;
        [SerializeField, Min(0f)] private float wavingDuration = 10f;

        private JJBCombatStateMachine stateMachine;

        private bool isLastWave;
        public float Time { get; private set; }

        private void Awake()
        {
            stateMachine = GetComponent<JJBCombatStateMachine>();
        }

        private void OnEnable()
        {
            stateMachine.OnStateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            stateMachine.OnStateChanged -= HandleStateChanged;
            StopTimer();
        }

        private void HandleStateChanged(JJBCombatState state)
        {
            StopTimer();

            switch (state)
            {
                case JJBCombatState.GameStart:
                    StartCoroutine(RunTimer(gameStartDuration, state));
                    break;

                case JJBCombatState.Selection:
                    StartCoroutine(RunTimer(selectionDuration, state));
                    break;

                case JJBCombatState.Waving:
                    StartCoroutine(RunTimer(wavingDuration, state));
                    break;
            }
        }

        private IEnumerator RunTimer(float duration, JJBCombatState state)
        {
            Time = duration;

            while (Time > 0f)
            {
                yield return null;
                Time = Mathf.Max(0f, Time - UnityEngine.Time.deltaTime);
            }

            if (stateMachine.State != state)
                yield break;

            CompleteState(state);
        }

        private void CompleteState(JJBCombatState state)
        {
            switch (state)
            {
                case JJBCombatState.GameStart:
                    stateMachine.GameStart();
                    break;

                case JJBCombatState.Selection:
                    stateMachine.Selection();
                    break;

                case JJBCombatState.Waving:
                    stateMachine.Waving(isLastWave);
                    break;
            }
        }

        private void StopTimer()
        {
            StopAllCoroutines();
            Time = 0f;
        }
    }
}