using UnityEngine;
using Zenject;

public class PlayerCharacter : BaseCharacter
{
    [Inject] private ICharacterInput _input;

    [Header("Speeds")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float jumpHeight = 2f;

    private void Update()
    {
        Vector3 localDir = new Vector3(_input.MoveAxis.x, 0f, _input.MoveAxis.y);
        Vector3 worldDir = transform.TransformDirection(localDir);

        if (_input.IsJumpPressed)
            movement.TryJump(jumpHeight);

        bool isRunning = _input.IsRunHeld && localDir.z > 0.01f;
        float speed = isRunning ? runSpeed : walkSpeed;

        movement.Move(worldDir, speed);

        float inputMag01 = Mathf.Clamp01(localDir.magnitude);
        _animation.UpdateAnimation(inputMag01, movement.IsGrounded, isRunning, movement.VerticalVelocity);
    }
}
