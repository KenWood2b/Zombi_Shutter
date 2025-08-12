using UnityEditor.ShaderGraph;
using UnityEngine;

public class CharacterMovement : MonoBehaviour, ICharacterMovement
{
    [SerializeField] private CharacterController controller;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float coyoteTime = 0.08f;
    [SerializeField] private float terminalVel = -40f;
    [SerializeField] private float airControl = 0.6f;

    private float _verticalVelocity;
    private bool _isGrounded;
    private float _lastGroundedTime;

    public bool IsGrounded => _isGrounded;
    public float VerticalVelocity => _verticalVelocity; 

    public void Move(Vector3 worldDirection, float speed)
    {
        if (!controller || !controller.enabled) return;

        _isGrounded = controller.isGrounded;
        if (_isGrounded)
            _lastGroundedTime = Time.time;

        if (_isGrounded && _verticalVelocity < 0f)
            _verticalVelocity = -2f;

        var horizontal = worldDirection;
        if (horizontal.sqrMagnitude > 1f) horizontal.Normalize();
        float control = _isGrounded ? 1f : airControl;
        horizontal *= speed * control;

        _verticalVelocity += gravity * Time.deltaTime;

        _verticalVelocity += gravity * Time.deltaTime;
        if (_verticalVelocity < terminalVel) _verticalVelocity = terminalVel;

        var motion = horizontal + Vector3.up * _verticalVelocity;
        controller.Move(motion * Time.deltaTime);
    }

    public bool TryJump(float height)
    {
        if (!controller || !controller.enabled) return false;

        bool canJump = _isGrounded || (Time.time - _lastGroundedTime) <= coyoteTime;
        if (!canJump) return false;

        _verticalVelocity = Mathf.Sqrt(height * -2f * gravity);
        return true;
    }
}
