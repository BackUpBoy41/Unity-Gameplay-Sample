using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundedState : PlayerState
{
    public PlayerGroundedState(PlayerScript player, string animBoolName) : base(player, animBoolName)
    {
    }

    public override void EnterState()
    {
        base.EnterState();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (FSM.currentState == FSM.CrouchState)
        {
            player.Movement.SetVelocityX(player.Wind.GetModifiedVelocity(0f, player.Weight.CrouchWindMultiplier));
        }
        else
        {
            player.Movement.SetVelocityX(player.Wind.GetModifiedVelocity(player.Data.MoveXSpeed * Input.LMoveInput.x, player.Weight.WindMultiplier));
        }

        player.Anim.FlipXCheck(Input.LMoveInput.x, player.transform);

        if (!player.Radar.OnGround)
        {
            FSM.ChangeState(FSM.InAirState);
            return;
        }

        if (Input.JumpInputPressed && !(player.FSM.currentState == player.FSM.CrouchState))
        {
            FSM.ChangeState(FSM.JumpState);
            return;
        }
        if (Input.CrouchInputPressed && FSM.currentState != FSM.CrouchState)
        {
            FSM.ChangeState(FSM.CrouchState);
            return;
        }

        if (Input.ToolInputPressed)
        {
            Input.UseToolInput();
            player.UseTool.RaiseWithPlayerScript(player);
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
