using UnityEngine;
using UnityEngine.InputSystem;

public class MoveInputHandler : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] PlayerMovement playerMove;

    #region Input

    void OnMove(InputValue val)
    {
        playerMove.moveDir = val.Get<Vector2>();
    }

    void OnLook(InputValue val)
    {
        playerMove.lookInp = val.Get<Vector2>();
    }

    void OnSprint(InputValue val)
    {
        playerMove.sprintInp = val.isPressed;
    }

    void OnJump(InputValue val)
    {
        playerMove.Jump();
    }

    #endregion

    #region Methods

    private void OnValidate()
    {
        if (playerMove != null) playerMove = GetComponent<PlayerMovement>();
    }

    #endregion
}
