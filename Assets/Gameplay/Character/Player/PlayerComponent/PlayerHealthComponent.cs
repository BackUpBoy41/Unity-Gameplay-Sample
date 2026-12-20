using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealthComponent : HealthComponent
{
    [SerializeField] private VenumDamageable venum;
    [SerializeField] private PoisonDamageable poison;

    public override void ResetHealth()
    {
        venum.ResetVenum();
        poison.ResetPoison();

        base.ResetHealth();
    }
}