using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PFFiniteStateMachine
{

    public PoisonousFlowerState CurrentState { get; private set; }
    public bool canChangeState = true;

    public void InitializeFirstState(PoisonousFlowerState StartingState)
    {
        CurrentState = StartingState;
        CurrentState.Enter();
    }
    public void ChangeState(PoisonousFlowerState newState)
    {
        if (canChangeState)
        {
            CurrentState.Exit();
            CurrentState = newState;
            CurrentState.Enter();
        }
        else if (!canChangeState)
        {
            return;
        }
    }
}
