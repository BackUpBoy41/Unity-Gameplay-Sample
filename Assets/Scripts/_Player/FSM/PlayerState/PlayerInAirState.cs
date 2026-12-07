using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInAirState : PlayerState
{ 
    protected bool hasLandOff;

    public PlayerInAirState(PlayerScript player, string animBoolName) : base(player, animBoolName)
    {
        hasLandOff = false;
    }

    public override void EnterState()
    {
        base.EnterState();
    }


    public override void LogicUpdate()
    {
        base.LogicUpdate();
        player.Anim.Animator.SetFloat("VelocityY", player.Movement.RB.velocity.y);

        player.Movement.SetVelocityX(player.Data.MoveXSpeed * player.Input.LMoveInput.x);

        if (player.Radar.OnGround && hasLandOff == false)
        {
            hasLandOff = true;
        }
        if (hasLandOff && player.Radar.OnGround)
        {          
            FSM.ChangeState(player.FSM.IdleState);
        }

        player.Anim.FlipXCheck(Input.LMoveInput.x, player.transform);
        

    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        if (Input.JumpInputPressed)
        {
            player.Data.CurrentGrav = player.Data.DefaultGrav;
        }
        if (!Input.JumpInputPressed && player.Data.CurrentGrav != player.Data.DownGrav)
        {
            player.Data.CurrentGrav = player.Data.DownGrav;
        }
        player.Movement.gravity.SetGravMultiplier(player.Data.CurrentGrav);

        player.Movement.gravity.SetGravity();

    }

    public override void ExitState()
    {
        player.Movement.gravity.SetGravMultiplier(player.Data.DefaultGrav);
        base.ExitState();
    }
}
