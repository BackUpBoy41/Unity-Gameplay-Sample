using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DamageableType : MonoBehaviour, IHitable
{
     
    public virtual void GetHit(int attackDamage)
    {

    }

}
