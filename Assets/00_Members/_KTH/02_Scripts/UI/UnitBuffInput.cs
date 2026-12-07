using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _00_Members._KTH._02_Scripts.UI
{
    public class UnitBuffInput : MonoBehaviour, Controls.IUIActions
    {
        public event Action OnClicked;

        private Controls _controls;

        private void Awake()
        {
            _controls = new Controls();
            _controls.UI.SetCallbacks(this);
        }

        private void OnEnable()
        {
            _controls.Enable();
        }

        private void OnDisable()
        {
            _controls.Dispose();
        }

        public void OnNavigate(InputAction.CallbackContext context)
        {
        }

        public void OnSubmit(InputAction.CallbackContext context)
        {
        }

        public void OnCancel(InputAction.CallbackContext context)
        {
        }

        public void OnPoint(InputAction.CallbackContext context)
        {
        }

        public void OnClick(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnClicked?.Invoke();
        }

        public void OnRightClick(InputAction.CallbackContext context)
        {
        }

        public void OnMiddleClick(InputAction.CallbackContext context)
        {
        }

        public void OnScrollWheel(InputAction.CallbackContext context)
        {
        }

        public void OnTrackedDevicePosition(InputAction.CallbackContext context)
        {
        }

        public void OnTrackedDeviceOrientation(InputAction.CallbackContext context)
        {
        }
    }
}