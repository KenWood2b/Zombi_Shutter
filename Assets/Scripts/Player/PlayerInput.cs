using UnityEngine;

namespace Player
{
    public class PlayerInput : MonoBehaviour
    {
        public Vector3 MoveDirection { get; private set; }
        public bool IsJumping { get; private set; }
        public bool IsRunning { get; private set; }
        public bool IsPunching => Input.GetKeyDown(KeyCode.Q);
        public bool IsShooting => Input.GetMouseButtonDown(0);

        public void ReadInput()
        {
            MoveDirection = new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            IsJumping = Input.GetButtonDown("Jump");
            IsRunning = Input.GetKey(KeyCode.LeftShift);
        }
    }
}
