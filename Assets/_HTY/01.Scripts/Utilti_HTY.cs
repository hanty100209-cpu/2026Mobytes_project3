using UnityEngine;
using UnityEngine.InputSystem;

public class Utilti_HTY : MonoBehaviour
{
    public static Utilti_HTY instance;
    private Camera _mainCam;
    [SerializeField] private TileTest_HTY _tile;

    public Vector2 _pointerPos {  get; private set; }

    private void Awake()
    {
        if(instance == null)
            instance = this;
        else
            Destroy(gameObject);
        _mainCam = Camera.main;
    }

    private void Update()
    {
        _pointerPos = _mainCam.ScreenToWorldPoint(Pointer.current.position.ReadValue());
        Debug.Log(_pointerPos);

        Vector2Int tilePos = new Vector2Int((int)_pointerPos.x,(int)_pointerPos.y);

        if (Pointer.current.press.wasPressedThisFrame)
        {
            _tile.ChangeTile(tilePos);
        }
    }
}
