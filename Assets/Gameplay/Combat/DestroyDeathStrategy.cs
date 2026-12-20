using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyDeathStrategy : DeathStrategy
{
    public override void Execute()
    {
        Destroy(transform.root.gameObject);
    }
}