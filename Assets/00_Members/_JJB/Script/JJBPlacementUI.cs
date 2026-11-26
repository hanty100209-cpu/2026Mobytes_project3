using System;
using _00_Members._JJB.Script;
using UnityEngine;

namespace _JJB.Script
{
    public class JJBPlacementUI : MonoBehaviour
    {
        [SerializeField] private GameObject placementPanel;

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
        }

        private void HandleStateChanged(JJBCombatState state)
        {
            placementPanel.SetActive(state == JJBCombatState.Selection);
        }
    }
}