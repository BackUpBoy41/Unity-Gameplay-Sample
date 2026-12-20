using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class PoisonousFlower : MonoBehaviour
{
    [field:SerializeField] public BeeFlower theBeeFlower { get; private set; }
    [field:SerializeField] public Animator Anim { get; private set; }
    #region fsmVariable
    private PFFiniteStateMachine fsm;
    private PoisonousFlowerIdleState Idle;
    private PoisonousFlowerCloseState Close;
    public bool sporeIsStopped = false;
    #endregion
    private void Awake()
    {
        InitializeFSM();
    }
    private void Start()
    {
        fsm.InitializeFirstState(Idle);
    }


    private void Update()
    {
        fsm.CurrentState.LogicUpdate();
    }

    private void InitializeFSM()
    {
       fsm = new PFFiniteStateMachine();
       Idle = new PoisonousFlowerIdleState(this, fsm, "idle");
       Close = new PoisonousFlowerCloseState(this, fsm, "close");
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !sporeIsStopped)
        {
            collision.GetComponentInChildren<PoisonDamageable>().GetHit(0);
        }

    }
    public IEnumerator CatchBee()
    {
        yield return new WaitForSeconds(0.5f);
        fsm.ChangeState(Close);
    }
}
