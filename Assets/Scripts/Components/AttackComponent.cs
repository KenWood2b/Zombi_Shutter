using UnityEngine;

public class AttackComponent : MonoBehaviour, IAttackComponent
{
    [SerializeField] private int damage = 10;

    public void Attack(IHealthComponent target)
    {
        target.TakeDamage(damage);
    }
}