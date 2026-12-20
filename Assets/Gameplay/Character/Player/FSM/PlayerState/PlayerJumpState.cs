using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJumpState : PlayerAbilityState
{
    public PlayerJumpState(PlayerScript player, string animBoolName) : base(player, animBoolName)
    {
        
    }

    public override void EnterState()
    {
        base.EnterState();
        player.Movement.SetVelocityY(player.Data.JumpForce * player.Weight.JumpMultiplier);
        isAbilityFired = true;
    }

    public override void ExitState()
    {
        base.ExitState();
    }

}
