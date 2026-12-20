using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;

public class PlayerAttackState : PlayerAbilityState
{
    private float baseAnimDuration;
    private float normalizedSpeed;
    private float currentAttackAnimDuration;
    private string UpAnimBoolName;

    public PlayerAttackState(PlayerScript player, string animBoolName, string UpAnimBoolName) : base(player, animBoolName)
    {
        canAbility = true;
        this.UpAnimBoolName = UpAnimBoolName;
        baseAnimDuration = player.Data.AttackAnim.length;
    }

    public override void EnterState() // pas de base.enter !!
    {
        isAbilityFired = false;
        if(Input.LMoveInput.y > 0.01f)
        {
            player.Anim.Animator.SetBool(UpAnimBoolName, true);
        }
        else if(Input.LMoveInput.y == 0)
        {
            player.Anim.Animator.SetBool(animBoolName, true);
        }
        else
        {
            player.Anim.Animator.SetBool(animBoolName, true);
        }
        normalizedSpeed = 1 / baseAnimDuration;
    }

    public override void ExitState() 
    {
        base.ExitState();
        player.Anim.Animator.SetBool(animBoolName, false);
        player.Anim.Animator.SetBool(UpAnimBoolName, false);
              
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate(); float windMultiplier = player.Weight.WindMultiplier;

        if (!player.Radar.OnGround)
        {
            windMultiplier *= player.Wind.AirborneWindMultiplier;
        }

        player.Movement.SetVelocityX(player.Wind.GetModifiedVelocity(player.Input.LMoveInput.x * player.Data.MoveXSpeed, windMultiplier));

        player.Anim.FlipXCheck(player.Input.LMoveInput.x, player.transform);
        player.Anim.Animator.speed = player.Data.AttackSpeed/ normalizedSpeed;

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
}
