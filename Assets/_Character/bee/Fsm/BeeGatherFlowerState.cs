using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeeGatherFlowerState : BeeState
{
    public BeeGatherFlowerState(Bee bee, BeeStateMachine fsm, BugData beeData, string animBoolName) : base(bee, fsm, beeData, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        bee.transform.position = bee.FlyState.TopOfFlower.position;
        bee.BodyCollider.isTrigger = true;
    }

    public override void Exit()
    {
        base.Exit();
        bee.BodyCollider.isTrigger = false;
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        bee.transform.position = bee.FlyState.TopOfFlower.position;
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
