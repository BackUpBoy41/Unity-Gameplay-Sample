using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeeShotState : BeeState
{
    private float currentShotAnimDuration;

    public BeeShotState(Bee bee, BeeStateMachine fsm, BugData beeData, string animBoolName) : base(bee, fsm, beeData, animBoolName)
    {
    }

    [SerializeField]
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

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
