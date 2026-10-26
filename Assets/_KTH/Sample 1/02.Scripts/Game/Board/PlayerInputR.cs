using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _KTH.Sample_1._02.Scripts.Game.Board
{
    public class PlayerInputR : MonoBehaviour, Controls.IPlayerActions
    {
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

        public event Action OnClick;
    }
}