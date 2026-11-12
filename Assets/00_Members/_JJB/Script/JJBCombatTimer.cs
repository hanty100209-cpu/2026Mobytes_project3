using System;
using System.Collections;
using UnityEngine;

namespace _JJB.Script
{
    public class JJBCombatTimer : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float gameStartDuration = 1f;

        private JJBCombatStateMachine stateMachine;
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

            if (state == JJBCombatState.GameStart)
                StartCoroutine(RunTimer(gameStartDuration, state));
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
            if (state == JJBCombatState.GameStart)
                stateMachine.GameStart();
        }

        private void StopTimer()
        {
            StopAllCoroutines();
            Time = 0f;
        }
    }
}