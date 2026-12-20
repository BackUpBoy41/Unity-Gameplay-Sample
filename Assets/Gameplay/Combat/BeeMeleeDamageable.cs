using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeeMeleeDamageable : MeleeDamageable
{
    [SerializeField] private Bee bee;

    public override void GetHit(int attackDamage, Rigidbody2D attacker)
    {
        base.GetHit(attackDamage);

        if (attacker != null)
        {
            bee.FocusAttack(attacker);
        }
    }
}