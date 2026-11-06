using System;
using UnityEngine;

namespace _JJB.Script
{
    public class JJBPlacementState : MonoBehaviour
    {
        [SerializeField] private SpawnManager_HTY spawnManager;

        private JJBCombatStateMachine stateMachine;

        private void Awake()
        {
            stateMachine = GetComponent<JJBCombatStateMachine>();
        }

        private void OnEnable()
        {
            stateMachine.OnStateChanged += HandleStateChanged;
            HandleStateChanged(stateMachine.State);
        }

        private void OnDisable()
        {
            stateMachine.OnStateChanged -= HandleStateChanged;
            spawnManager.SetPlacementEnabled(false);
        }

        private void HandleStateChanged(JJBCombatState state)
        {
            spawnManager.SetPlacementEnabled(state == JJBCombatState.Selection);
        }
    }
}