using UnityEngine;

public class HealthComponent : MonoBehaviour, IHealthComponent
{
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    private void Awake() => currentHealth = maxHealth;

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
            Destroy(gameObject);
    }
}