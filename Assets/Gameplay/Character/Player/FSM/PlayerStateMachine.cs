using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStateMachine 
{

    public PlayerIdleState IdleState { get; private set; }
    public PlayerRunState RunState { get; private set; }
    public PlayerJumpState JumpState { get; private set; }
    public PlayerInAirState InAirState { get; private set; }
    public PlayerAttackState AttackState { get; private set; }
    public PlayerMiningState MiningState { get; private set; }
    public PlayerCrouchState CrouchState { get; private set; }

    public PlayerState currentState;
    public bool canChangeState = true;

    public void Init(PlayerScript player)
    {

        IdleState = new PlayerIdleState(player, "Idle");
        RunState = new PlayerRunState(player, "Run");
        JumpState = new PlayerJumpState(player, "InAir");
        InAirState = new PlayerInAirState(player, "InAir");
        AttackState = new PlayerAttackState(player, "Attack", "AttackUp");
        MiningState = new PlayerMiningState(player, "Mining");
        CrouchState = new PlayerCrouchState(player, "Crouch");
    }

    public void Initialize(PlayerState firstState)
    {
        currentState = firstState;
        currentState.EnterState();
    }
    public void ChangeState(PlayerState newState)
    {
        if (canChangeState)
        {
            currentState.ExitState();
            currentState = newState;
            currentState.EnterState();
        }
        else
        {
            Debug.Log("On ne peut pas changer d'état");
        }
    } 
}

