using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMiningState : PlayerAbilityState
{
    public PlayerMiningState(PlayerScript player, string animBoolName) : base(player, animBoolName)
    {
    }

    public override void EnterState()
    {
        base.EnterState();
    }


    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (player.Anim.Animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
        {
            player.Anim.Animator.speed = 1;
            isAbilityFired = true;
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
