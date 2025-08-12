using UnityEngine;
using Zenject;

public abstract class BaseCharacter : MonoBehaviour
{
    protected ICharacterMovement movement;
    protected ICharacterAnimation _animation;
    protected IAttackComponent attackComponent;

    [Inject]
    public void Construct(ICharacterMovement movement, ICharacterAnimation animation, IAttackComponent attackComponent)
    {
        this.movement = movement;
        this._animation = animation;
        this.attackComponent = attackComponent;
    }
}