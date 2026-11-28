using System;
using _00_Members._JJB.Script;
using UnityEngine;

namespace _JJB.Script
{
    public class JJBPlacementUI : MonoBehaviour
    {
        [SerializeField] private GameObject placementPanel;
        [SerializeField] private GameObject placementButton;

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
            bool selecting = state == JJBCombatState.Selection;
            placementPanel.SetActive(selecting);
            if (placementButton != null)
                placementButton.SetActive(selecting);
        }
    }
}
