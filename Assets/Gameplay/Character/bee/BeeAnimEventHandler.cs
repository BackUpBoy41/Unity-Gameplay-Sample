using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeeAnimEventHandler : MonoBehaviour
{
    [SerializeField] private Bee bee;
    [SerializeField] private GameObject BeeBullet;
    [SerializeField] private Bullet bulletscript;
    
  

    public void ShootBullet()
    {
        Vector2 beeShootingStartingPoint = new Vector2(bee.transform.position.x, bee.transform.position.y - bee.Data.BulletshotOffset);
        bee.AttackState.canShoot = false;
        GameObject theactualBullet = Instantiate(BeeBullet, beeShootingStartingPoint,Quaternion.identity);
        theactualBullet.GetComponent<BulletAnimEventHandler>().Initialization(bee.rb);
        theactualBullet.GetComponent<Bullet>().Initialize(bee);

    }

    public void BackToAttackState()
    {
        bee.fsm.ChangeState(bee.AttackState);
    }
}
