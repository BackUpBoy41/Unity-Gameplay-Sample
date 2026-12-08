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

        player.Levitation.UpdateLevitation();

        player.Anim.Animator.SetFloat(
            "VelocityY", player.Movement.RB.velocity.y); 
        
        player.Movement.SetVelocityX(
    player.Wind.GetModifiedVelocity(
        player.Data.MoveXSpeed * Input.LMoveInput.x,
        player.Weight.WindMultiplier *
        player.Wind.AirborneWindMultiplier));
        bool wasFacingRight = player.Anim.isFacingRight;

        player.Anim.FlipXCheck(
            Input.LMoveInput.x, player.transform);

        if (wasFacingRight != player.Anim.isFacingRight &&
            player.Levitation.IsLevitating)
        {
            float boost = player.Levitation.TryTurnBoost();

            if (boost > 0f)
            {
                player.Movement.SetVelocityY(
                    player.Movement.RB.velocity.y + boost);
            }
        }

        if (player.Radar.OnGround &&
            player.Movement.RB.velocity.y <= 0f)
        {
            FSM.ChangeState(player.FSM.IdleState);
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

        // Levitation
        if (player.Levitation.IsLevitating)
        {
            player.Movement.gravity.SetGravMultiplier(
                player.Levitation.LevitationGravity);

            player.Movement.gravity.SetGravity();
            return;
        }

        // Normal jump and fall
        if (!Input.JumpInputPressed)
            player.Data.CurrentGrav = player.Data.JumpCutOff;

        else if (player.Movement.RB.velocity.y > 0f)
            player.Data.CurrentGrav = player.Data.UpGrav;

        else
            player.Data.CurrentGrav =
                player.Data.DownGrav * player.Weight.GlideMultiplier;

        player.Data.CurrentGrav *= player.Weight.GravityMultiplier;

        player.Movement.gravity.SetGravMultiplier(player.Data.CurrentGrav);
        player.Movement.gravity.SetGravity();

        // Fall speed limit
        float fallLimit = Input.JumpInputPressed
            ? player.Weight.GlideFallSpeed
            : player.Weight.MaxFallSpeed;

        Rigidbody2D rb = player.Movement.RB;

        if (rb.velocity.y < -fallLimit)
        {
            rb.velocity = new Vector2(rb.velocity.x, -fallLimit);
        }
    }
    public override void ExitState()
    {
        
        player.Levitation.StopLevitation();
        player.Movement.gravity.SetGravMultiplier(player.Data.DefaultGrav);
        base.ExitState();

    }
}
