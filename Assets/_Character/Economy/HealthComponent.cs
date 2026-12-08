using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
public class HealthComponent : MonoBehaviour, IKillable
{
    [SerializeField] protected int currentHealth;
    [SerializeField] private GameEvent PlayerHealthChanged;
    public Flash flash;  //flash est là pour les DamageableTypes, ne pas l'enlever
  
    private void Update()
    {
        if (currentHealth <= 0)
        {
            Die();
        }
    }


    public virtual void TakeDamage(int attackDamage)
    {
        currentHealth -= attackDamage;
        PlayerHealthChanged?.RaiseWithInt(currentHealth);
    }
    public virtual void Die()
    {
        Destroy(this.transform.root.gameObject);
    }
}
