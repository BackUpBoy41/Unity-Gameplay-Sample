using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Bee : MonoBehaviour, INeedTarget
{
    [field: SerializeField] public BugData Data { get; private set; }
    [field: SerializeField] public bool isFriend { get; private set; }
    #region playerComponent
    [SerializeField] public BeeRadarComponent Radar { get; private set; }
    [field: SerializeField] public GameObject AnimComponent { get; private set; }
    [field: SerializeField] public HealthComponent Health { get; private set; }
    public Animator anim;
    public Rigidbody2D currentTarget;
    public BeeAnimEventHandler AnimEvent;
    #endregion
    #region fsmVariable
    public BeeStateMachine fsm;
    public BeeFlyState FlyState;
    public BeeAttackState AttackState;
    public BeeShotState ShotState;
    public BeeGatherFlowerState GatherFlowerState;
    #endregion
    #region OthersVariables
    [SerializeField] public Vector2 flyCenter { get; private set; }
    public bool isBeeFriend { get; private set; }
    [field: SerializeField] public Rigidbody2D rb { get; private set; }
    [SerializeField] private GameEvent SwarmAttacked;
    [SerializeField] public CircleCollider2D BodyCollider;
    #endregion
    #region Framebased Methods

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Radar = GetComponentInChildren<BeeRadarComponent>();

        flyCenter = new Vector2(transform.position.x, transform.position.y);

        InitializeFSM();

    }

    void Start()
    {
       
            fsm.InitializeFirstState(FlyState);
        
    }

    void Update()
    {
        this.transform.position = new Vector3(transform.position.x, transform.position.y, 0);
        fsm.CurrentState.LogicUpdate();
    }

    private void FixedUpdate()
    {
        fsm.CurrentState.PhysicsUpdate();
    }
    #endregion
    #region Others Methods

    public void ChangeBehavior()
    {
        isBeeFriend = true;
    }

    private void InitializeFSM()
    {
        InitializeStateMachine();
    }

    private void InitializeStateMachine()
    {
        fsm = new BeeStateMachine();

        FlyState = new BeeFlyState(this, fsm, Data, "fly");
        AttackState = new BeeAttackState(this, fsm, Data, "fly");
        ShotState = new BeeShotState(this, fsm, Data, "shot");
        GatherFlowerState = new BeeGatherFlowerState(this, fsm, Data, "gather");
    }

    public void BeeCounterAttack(Rigidbody2D target)
    {
        if (FlyState.isThereFlower)
            return;

        GetTarget(target);

        if (fsm.CurrentState == FlyState)
        {
            fsm.ChangeState(AttackState);
        }
    }

    public void FocusAttack(Rigidbody2D target)
    {
        //Debug.Log("FocusAttack target : " + target);
        SwarmAttacked?.RaiseWithrb(target);
    }
    public void GetTarget(Rigidbody2D target)
    {
        //Debug.Log("GetTarget target : " + target);
        currentTarget = target;
    }
    #endregion
}
