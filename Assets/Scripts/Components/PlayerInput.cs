using UnityEngine;

public class PlayerInput : MonoBehaviour, ICharacterInput
{
    public Vector2 MoveAxis => new Vector2(Input.GetAxisRaw("Horizontal"),
                                           Input.GetAxisRaw("Vertical"));
    public bool IsJumpPressed => Input.GetKeyDown(KeyCode.Space);
    public bool IsAttacking => Input.GetMouseButtonDown(0);
    public bool IsRunHeld => Input.GetKey(KeyCode.LeftShift);
}
