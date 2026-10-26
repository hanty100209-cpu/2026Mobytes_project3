using UnityEngine;
using UnityEngine.InputSystem;

public class JHY_PlayerInput : MonoBehaviour
{
    public Vector2 MoveDir { get; private set; }
    public void OnMove(InputValue value)
    {
        MoveDir = value.Get<Vector2>();
    }
}

