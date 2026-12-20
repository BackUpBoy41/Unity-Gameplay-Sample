using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoisonousFlowerCloseState : PoisonousFlowerState
{
    public PoisonousFlowerCloseState(PoisonousFlower thisPFlower, PFFiniteStateMachine fsm, string PlayerAnimBoolName) : base(thisPFlower, fsm, PlayerAnimBoolName )
    {
    }

    public override void CheckTriggers()
    {
        base.CheckTriggers();
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
    }
}
