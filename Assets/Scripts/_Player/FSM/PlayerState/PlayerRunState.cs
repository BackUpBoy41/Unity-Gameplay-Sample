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

        if (FSM.currentState != this)
            return;

        if (Input.LMoveInput.x == 0)
        {
            FSM.ChangeState(player.FSM.IdleState);
            return;
        }
        if (player.Radar.OnGround && FSM.canChangeState &&
    player.Levitation.TryStartLevitation(
        player.Weight.Lightness, true))
        {
            Debug.Log("LEVITATION DECLENCHEE");

            player.Movement.gravity.SetGravMultiplier(
                player.Levitation.LevitationGravity);

            player.Movement.gravity.SetGravity();

            player.Movement.SetVelocityY(player.Levitation.LiftSpeed);
            Debug.Log($"LiftSpeed: {player.Levitation.LiftSpeed}");
            Debug.Log($"Velocity: {player.Movement.RB.velocity}");
            Debug.Log($"CanSetVelocity: {player.Movement.CanSetVelocity}");
            Debug.Log($"GravityScale: {player.Movement.RB.gravityScale}");

            FSM.ChangeState(player.FSM.InAirState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
    public override void ExitState()
    {
        if (!player.Levitation.IsLevitating)
            player.Levitation.StopLevitation();

        base.ExitState();
    }
}
