using _00_Members._JJB.Script;
using _00_Members._KTH._02_Scripts.Data;
using CSILib.SoundManager.RunTime;
using NavMeshPlus.Components;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Utility_HTY : MonoSingleton<Utility_HTY>
{
    public Camera _mainCam;
    public UnitDataListSO unitList;
    public Vector2 _pointerPos => _mainCam != null && Pointer.current != null
        ? _mainCam.ScreenToWorldPoint(Pointer.current.position.ReadValue())
        : Vector2.zero;
    public Transform _ghost;
    [SerializeField] private NavMeshSurface _surface;
    public JJBWaveManager _jBaveManager;
    public GameObject _attackRange;
    public CheckTileGo_HTY _checkNav;

    private void Awake()
    {
        _mainCam = Camera.main;
    }

    public void BakeNav()
    {
        StartCoroutine(NavCol());
    }

    private IEnumerator NavCol()
    {
        yield return new WaitForFixedUpdate();
        _surface.BuildNavMesh();
    }

    public bool GetCanGo() => _checkNav._canGo;
}
