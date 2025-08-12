using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMoveComponent : BaseMoveComponent
{
    private CharacterController _controller;
    private Vector3 _velocity;
    private float _gravity = -9.81f;
    public bool _isGrounded;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    public override void Move(Vector3 direction, float speed)
    {
        _isGrounded = _controller.isGrounded;
        if (_isGrounded && _velocity.y < 0)
            _velocity.y = 0f;

        _controller.Move(direction * speed * Time.deltaTime);

        _velocity.y += _gravity * Time.deltaTime;
        _controller.Move(_velocity * Time.deltaTime);
    }

    public void Jump(float jumpHeight)
    {
        if (_isGrounded)
            _velocity.y = Mathf.Sqrt(jumpHeight * -2f * _gravity);
    }
}
