using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdleState : PlayerGroundedState
{
    public PlayerIdleState(PlayerScript player, string animBoolName) : base(player, animBoolName)
    {
    }

    public override void EnterState()
    {
        base.EnterState();

    }

    public override void ExitState()
    {
        base.ExitState();
    }

     public override void LogicUpdate()
    {
        base.LogicUpdate();

        if(Input.LMoveInput.x != 0)
        {
            FSM.ChangeState(player.FSM.RunState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

}
