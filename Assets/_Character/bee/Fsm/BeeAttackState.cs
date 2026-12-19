using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class BeeAttackState : BeeState
{
    public float ShotReloadTime = 1.5f;
    private float beeAimingCD = 0f;
    public bool canShoot;

    public BeeAttackState(Bee bee, BeeStateMachine fsm, BugData beeData, string animBoolName) : base(bee, fsm, beeData, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        //Debug.Log(bee.name + " enters AttackState");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (!bee.Radar.isTargetInAttackRange)
        {
            fsm.ChangeState(bee.FlyState);
            return;
        }
        if (!bee.Radar.isTargetInAttackRange)
        {
            Debug.Log(bee.name + " retourne en FlyState");
            fsm.ChangeState(bee.FlyState);
            return;
        }
        //Debug.Log(bee.name + " AttackRange: " + bee.Radar.isTargetInAttackRange + " ShootingRange: " + bee.Radar.isTargetInShootingRange)
        if (bee.Radar.isTargetInAttackRange && !bee.Radar.isTargetInShootingRange)
        {
            Vector3 direction = (bee.currentTarget.transform.position - bee.transform.position).normalized;

            // Calcule le mouvement à appliquer à l'objet
            Vector3 movement = direction * bee.Data._flySpeed * Time.deltaTime * bee.Data.AttackFlyBuff;

            bee.transform.Translate(movement);
        }
        else if (bee.Radar.isTargetInAttackRange && bee.Radar.isTargetInShootingRange)
        {
            if (canShoot)
            {
                fsm.ChangeState(bee.ShotState);
            }
            else if (!canShoot)
            {
                ShotReloadTime -= Time.deltaTime;
                beeAimingCD -= Time.deltaTime;

                if (beeAimingCD <= 0)
                {
                    beeAimingCD = bee.Data.BeeAttackDamping;
                    Vector3 direction = (bee.transform.position - bee.currentTarget.transform.position).normalized;

                    // Calcule le mouvement à appliquer à l'objet (inverse de la direction)
                    Vector3 movement = direction * bee.Data._flySpeed * Time.deltaTime * bee.Data.AttackFlyBuff;

                    // Déplace l'objet dans la direction opposée de la cible
                    bee.transform.Translate(movement);
                }

                if (ShotReloadTime <= 0)
                {
                    ShotReloadTime = bee.Data.ShotFireRate;
                    canShoot = true;
                }

            }
        }

    }
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }


}


