using UnityEngine;
using UnityEngine.InputSystem;

public class JHY_Player : MonoBehaviour
{
    public JHY_PlayerInput InputCompo { get; private set; }
    public JHY_PlayerMovement MoveCompo { get; private set; }

    private void Awake()
    {
        InputCompo = GetComponent<JHY_PlayerInput>();
        MoveCompo = GetComponent<JHY_PlayerMovement>();

    }

    private void Update()
    {
        MoveCompo.SetDir(InputCompo.MoveDir);
    }
}
