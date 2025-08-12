using UnityEngine;

public class PlayerAnimation : MonoBehaviour, ICharacterAnimation
{
    [SerializeField] private Animator _animator;

    private static readonly int MoveSpeed = Animator.StringToHash("MoveSpeed");
    private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");
    private static readonly int IsRunning = Animator.StringToHash("IsRunning");
    private static readonly int VertSpeed = Animator.StringToHash("VertSpeed");


    public void UpdateAnimation(float speed, bool isGrounded, bool isRunning, float vertSpeed)
    {
        _animator.SetFloat(MoveSpeed, speed);
        _animator.SetBool(IsGrounded, isGrounded);
        _animator.SetBool(IsRunning, isRunning);
        _animator.SetFloat(VertSpeed, vertSpeed);
    }


    public void PlayShoot() => _animator.SetTrigger("Shoot");
    public void PlayPunch() => _animator.SetTrigger("Punch");
}