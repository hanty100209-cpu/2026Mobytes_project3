using System;
using _00_Members._JJB.Script;
using UnityEngine;

namespace _JJB.Script
{
    public class JJBPlacementUI : MonoBehaviour
    {
        [SerializeField] private GameObject placementPanel;
        [SerializeField] private GameObject placementButton;
        [SerializeField] private RectTransform waveItemBar;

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

            if (waveItemBar == null)
                return;

            bool waving = state == JJBCombatState.Waving;
            if (waving)
            {
                Rect safeArea = Screen.safeArea;
                float bottom = safeArea.yMin / Screen.height;
                waveItemBar.anchorMin = new Vector2(safeArea.xMin / Screen.width, bottom);
                waveItemBar.anchorMax = new Vector2(safeArea.xMax / Screen.width, bottom);
            }

            waveItemBar.gameObject.SetActive(waving);
        }
    }
}
