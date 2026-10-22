using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _00_Scripts
{
    public class PlayerInputR : MonoBehaviour, Controls.IPlayerActions
    {
        public event Action OnClick;

        private Controls _controls;

        private void Awake()
        {
            _controls = new Controls();
            _controls.Player.SetCallbacks(this);
        }

        private void OnEnable()
        {
            _controls.Player.Enable();
        }

        private void OnDisable()
        {
            _controls.Player.Disable();
        }

        public void OnSelect(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnClick?.Invoke();
        }
    }
}