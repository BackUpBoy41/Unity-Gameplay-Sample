using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HealthComponent : MonoBehaviour, IKillable
{
    [SerializeField] protected int currentHealth;
    [SerializeField] protected int maxHealth;
    [SerializeField] private GameEvent HealthChanged;
    [SerializeField] private DeathStrategy deathStrategy;

    public Flash flash;

    private bool isDead;

    private void Update()
    {
        if (currentHealth <= 0 && !isDead)
        {
            Die();
        }
    }

    public virtual void TakeDamage(int attackDamage)
    {
        if (isDead)
        {
            return;
        }

        currentHealth -= attackDamage;
        if (HealthChanged != null)
        {
            HealthChanged?.RaiseWithInt(currentHealth);
        }
    }

    public virtual void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        deathStrategy.Execute();
    }

    public virtual void ResetHealth()
    {
        currentHealth = maxHealth;
        isDead = false;
        HealthChanged?.RaiseWithInt(currentHealth);
    }
}