using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCrouchState : PlayerGroundedState
{
    public PlayerCrouchState(PlayerScript player, string animBoolName) : base(player, animBoolName)
    {
    }

    public override void EnterState()
    {
        Debug.Log("On crouch les gars, on crouch ! ");
        base.EnterState();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (!Input.CrouchInputPressed)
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
