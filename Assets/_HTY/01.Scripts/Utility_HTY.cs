using CSILib.SoundManager.RunTime;
using UnityEngine;
using UnityEngine.InputSystem;

public class Utility_HTY : MonoSingleton<Utility_HTY>
{
    private Camera _mainCam;
    public Vector2 _pointerPos { get; private set; }


    private void Awake()
    {
        _mainCam = Camera.main;
    }

    private void Update()
    {
        _pointerPos = _mainCam.ScreenToWorldPoint(Pointer.current.position.ReadValue());
    }
}
