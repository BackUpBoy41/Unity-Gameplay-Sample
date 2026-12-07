using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRunState : PlayerGroundedState
{
    public PlayerRunState(PlayerScript player, string animBoolName) : base(player, animBoolName)
    {
    }

    public override void EnterState()
    {
        base.EnterState();
    }


    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (Input.LMoveInput.x == 0)
        {
            FSM.ChangeState(player.FSM.IdleState); 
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
