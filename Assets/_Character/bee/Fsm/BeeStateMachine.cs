using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeeStateMachine 
{
    public BeeState CurrentState { get; private set; }
    public void InitializeFirstState(BeeState StartingState)
    {
        CurrentState = StartingState;
        CurrentState.Enter();
    }
    public void ChangeState(BeeState newState)
    {
       
            CurrentState.Exit();
            CurrentState = newState;
            CurrentState.Enter();
    }
}
