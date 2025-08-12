using UnityEngine;
using Zenject;

public class EnemyController : MonoBehaviour
{
    [Inject] private EnemyMoveComponent _moveComponent;
    [Inject] private AttackComponent _attackComponent;

    [SerializeField] private Transform playerTarget;
    [SerializeField] private float attackDistance = 2f;
    [SerializeField] private float moveSpeed = 3.5f;

    private void Update()
    {
        if (Vector3.Distance(transform.position, playerTarget.position) > attackDistance)
        {
            _moveComponent.Move(playerTarget.position, moveSpeed);
        }
        else
        {
            var health = playerTarget.GetComponent<HealthComponent>();
            if (health != null)
                _attackComponent.Attack(health);
        }
    }
}
