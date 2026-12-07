using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerState
{
    protected PlayerScript player;
    protected PlayerInputHandler Input;
    protected PlayerStateMachine FSM;

    protected string animBoolName;

    public PlayerState(PlayerScript player, string animBoolName)
    {
        this.player = player;
        this.animBoolName = animBoolName;
        this.FSM = player.FSM;
        this.Input = player.Input;
        
    }

    public virtual void EnterState()
    {
        player.Anim.Animator.SetBool(animBoolName, true);
    }

    public virtual void LogicUpdate()
    {

    }

    public virtual void PhysicsUpdate()
    {

    }

    public virtual void ExitState()
    {
        player.Anim.Animator.SetBool(animBoolName, false);
    }

    
}
