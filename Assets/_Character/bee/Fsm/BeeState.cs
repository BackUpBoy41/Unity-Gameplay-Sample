using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeeState
{ 
       protected Bee bee;
       protected BeeStateMachine fsm;
       protected BugData Data;
       private string animBoolName;

        public BeeState(Bee bee, BeeStateMachine fsm, BugData beeData, string animBoolName)
        {
            this.bee = bee;
            this.fsm = fsm;
            this.Data =beeData;
            this.animBoolName = animBoolName;
        }
    public virtual void Enter()
    {
        bee.anim.SetBool(animBoolName, true);
       
    }
    public virtual void Exit()
    {
        bee.anim.SetBool(animBoolName, false);
    }
    public virtual void LogicUpdate()
    {
    }
    public virtual void PhysicsUpdate()
    {

    }
  
}
