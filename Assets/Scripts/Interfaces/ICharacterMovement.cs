using System;

public interface ICharacterMovement
{
    void Move(UnityEngine.Vector3 direction, float speed);
    bool TryJump(float height);
    bool IsGrounded { get; }

    float VerticalVelocity { get; }
}