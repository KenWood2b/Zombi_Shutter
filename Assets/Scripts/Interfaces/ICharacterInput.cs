using UnityEngine;

public interface ICharacterInput
{
    Vector2 MoveAxis { get; }
    bool IsJumpPressed { get; }
    bool IsAttacking { get; }
    bool IsRunHeld { get; }
}