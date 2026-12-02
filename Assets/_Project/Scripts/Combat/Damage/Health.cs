using System;
using UnityEngine;

public sealed class Health : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 100;

    private int currentHealth;
    private bool depletionRaised;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDepleted => currentHealth <= 0;

    public event Action<int, int> HealthChanged;
    public event Action Depleted;

    private void Awake()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = maxHealth;
    }

    public int TakeDamage(int damage)
    {
        if (IsDepleted || damage <= 0)
            return 0;

        int previousHealth = currentHealth;
        currentHealth = Mathf.Max(0, currentHealth - damage);
        int appliedDamage = previousHealth - currentHealth;

        HealthChanged?.Invoke(currentHealth, maxHealth);
        if (IsDepleted && !depletionRaised)
        {
            depletionRaised = true;
            Depleted?.Invoke();
        }

        return appliedDamage;
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        depletionRaised = false;
        HealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public int GetCurrentHealth() => currentHealth;
    public int GetMaxHealth() => maxHealth;
}
