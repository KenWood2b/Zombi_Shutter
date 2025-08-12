using UnityEngine;
using Zenject;

public class PlayerInstaller : MonoInstaller
{
    [SerializeField] private PlayerCharacter player;
    [SerializeField] private CharacterMovement movement;
    [SerializeField] private PlayerAnimation _animation;
    [SerializeField] private AttackComponent attack;
    [SerializeField] private HealthComponent health;
    [SerializeField] private PlayerInput input;

    public override void InstallBindings()
    {
        Container.Bind<ICharacterMovement>().FromInstance(movement).AsSingle();
        Container.Bind<ICharacterAnimation>().FromInstance(_animation).AsSingle();
        Container.Bind<IAttackComponent>().FromInstance(attack).AsSingle();
        Container.Bind<IHealthComponent>().FromInstance(health).AsSingle();
        Container.Bind<ICharacterInput>().FromInstance(input).AsSingle();
        Container.Bind<PlayerCharacter>().FromInstance(player).AsSingle();
    }
}