using UnityEngine;
using UnityEngine.InputSystem;

namespace _KTH.Sample_2._01_Scripts
{
    public static class Utils
    {
        private static Camera _mainCam;

        public static Vector3 GetMouseWorldPos()
        {
            if (_mainCam == null) _mainCam = Camera.main;

            var mousePos = _mainCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0;
            return mousePos;
        }
    }
}