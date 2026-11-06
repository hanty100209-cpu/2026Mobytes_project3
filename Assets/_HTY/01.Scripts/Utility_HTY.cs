using CSILib.SoundManager.RunTime;
using UnityEngine;
using UnityEngine.InputSystem;

public class Utility_HTY : MonoSingleton<Utility_HTY>
{
    private Camera _mainCam;
    public Vector2 _pointerPos { get; private set; }
    public Transform _ghost;
    private Pointer pointer;

    private void Awake()
    {
        _mainCam = Camera.main;
        pointer = Pointer.current;
    }

    private void Update()
    {
        _pointerPos = _mainCam.ScreenToWorldPoint(pointer.position.ReadValue());
    }

}
