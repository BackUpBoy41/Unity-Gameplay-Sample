using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoisonousFlowerState 
{
    protected PFFiniteStateMachine fsm;
    protected PoisonousFlower PFlower;
    protected string animBoolName;
    public PoisonousFlowerState(PoisonousFlower thisPFlower, PFFiniteStateMachine fsm,  string PlayerAnimBoolName)
    {
        PFlower = thisPFlower;
        this.fsm = fsm;
        this.animBoolName = PlayerAnimBoolName;
    }

    public virtual void CheckTriggers() { }
    public virtual void Enter()
    {
        CheckTriggers();
        PFlower.Anim.SetBool(animBoolName, true);
    }
    public virtual void Exit()
    {
        PFlower.Anim.SetBool(animBoolName, false);
    }
    public virtual void LogicUpdate()
    {
        CheckTriggers();
    }
}
