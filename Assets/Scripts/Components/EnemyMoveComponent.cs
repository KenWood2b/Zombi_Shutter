using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMoveComponent : BaseMoveComponent
{
    private NavMeshAgent _agent;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
    }

    public override void Move(Vector3 targetPosition, float speed)
    {
        _agent.speed = speed;
        _agent.SetDestination(targetPosition);
    }
}
