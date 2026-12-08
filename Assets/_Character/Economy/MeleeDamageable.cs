using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeDamageable : DamageableType, IHitable
{
    [SerializeField] protected HealthComponent Economy;
    [SerializeField] protected Flash flash;

    public override void GetHit(int attackDamage)
    {
        flash.PlayFlashAnimation(Color.white);
        Economy.TakeDamage(attackDamage); 
    }
    public virtual void GetHit(int attackDamage, Rigidbody2D attacker)
    {
        GetHit(attackDamage);
    }
}
