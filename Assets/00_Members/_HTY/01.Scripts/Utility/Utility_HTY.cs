using _00_Members._KTH._02_Scripts.Data;
using CSILib.SoundManager.RunTime;
using NavMeshPlus.Components;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Utility_HTY : MonoSingleton<Utility_HTY>
{
    private Camera _mainCam;
    public UnitDataListSO unitList;
    public Vector2 _pointerPos { get; private set; }
    public Transform _ghost;
    private Pointer pointer;
    [SerializeField] private NavMeshSurface _surface;

    private void Awake()
    {
        _mainCam = Camera.main;
        pointer = Pointer.current;
    }

    private void Update()
    {
        _pointerPos = _mainCam.ScreenToWorldPoint(pointer.position.ReadValue());
    }

    public void BakeNav()
    {
        Debug.Log("bake");
        _surface.RemoveData();
        _surface.BuildNavMesh();
    }
}
