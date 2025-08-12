using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 2f;
        [SerializeField] private float runSpeed = 5f;
        [SerializeField] private float jumpHeight = 2f;
        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private float mouseSensitivity = 3f;

        private CharacterController _controller;
        private Vector3 _velocity;
        private bool _isGrounded;

        private Transform _cameraRoot; 

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _cameraRoot = Camera.main.transform.parent;
        }

        public void Move(Vector2 input, bool isRunning, bool isJumping)
        {
            _isGrounded = _controller.isGrounded;
            if (_isGrounded && _velocity.y < 0)
                _velocity.y = 0f;

            float moveInput = input.y;
            float speed = isRunning ? runSpeed : walkSpeed;
            Vector3 move = transform.forward * moveInput;
            _controller.Move(move * speed * Time.deltaTime);

            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            transform.Rotate(Vector3.up * mouseX);

            if (_cameraRoot != null)
                _cameraRoot.rotation = transform.rotation;

            if (isJumping && _isGrounded)
                _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            _velocity.y += gravity * Time.deltaTime;
            _controller.Move(_velocity * Time.deltaTime);
        }
    }
}
