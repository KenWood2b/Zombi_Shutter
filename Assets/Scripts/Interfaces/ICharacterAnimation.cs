public interface ICharacterAnimation
{
    void UpdateAnimation(float speed, bool isGrounded, bool isRunning, float vertSpeed);
    void PlayShoot();
    void PlayPunch();
}