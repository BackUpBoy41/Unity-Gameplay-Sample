using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAbilityState : PlayerState
{
    public bool canAbility { get; protected set; } = false;
    public bool isAbilityFired { get; protected set; } = false;

    public PlayerAbilityState(PlayerScript player, string animBoolName) : base(player, animBoolName)
    {
    }

    public override void EnterState()
    {
        
        base.EnterState();
        isAbilityFired = false;
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (!isAbilityFired)
            return;

        if (FSM.currentState == FSM.JumpState || !player.Radar.OnGround)
        {
            FSM.ChangeState(FSM.InAirState);
        }
        else
        {
            FSM.ChangeState(FSM.IdleState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    public override void ExitState()
    {
        base.ExitState();
    }
}
