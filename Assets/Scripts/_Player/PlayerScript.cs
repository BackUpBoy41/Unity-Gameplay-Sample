using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{

    [field: SerializeField] public PlayerData Data { get; private set; }

    [field: SerializeField] public PlayerInputHandler Input { get; private set; }
    [SerializeField] private DialogueManager dialogueManager;
    public PlayerStateMachine FSM { get; private set; }

    public MovementComponent Movement { get; private set; }
    public RadarComponent Radar { get; private set; }
    public CombatComponent Combat { get; private set; }
    public AnimComponent Anim { get; private set; }
    public WeightComponent Weight { get; private set; }
    public LevitationComponent Levitation { get; private set; }
    public WindComponent Wind { get; private set; }
    public HealthComponent Health { get; private set; }
    public VenumDamageable Venum { get; private set; }
    public PoisonDamageable Poison { get; private set; }

    [field: SerializeField] public GameEvent UseTool { get; private set; }

    [SerializeField] private SceneLoaderRadar sceneLoaderRadar;

    private bool isRespawning;

    private void Awake()
    {

        Movement = GetComponentInChildren<MovementComponent>();
        Movement.Init(this);

        Radar = gameObject.GetComponentInChildren<RadarComponent>();
        Radar.Init(this);

        Combat = gameObject.GetComponentInChildren<CombatComponent>();
        Combat.Init(this);

        Anim = gameObject.GetComponentInChildren<AnimComponent>();
        Anim.Init(this);

        Weight = GetComponentInChildren<WeightComponent>();
        Levitation = GetComponentInChildren<LevitationComponent>();
        Wind = GetComponentInChildren<WindComponent>();
        Health = GetComponentInChildren<HealthComponent>();

        FSM = new PlayerStateMachine();
        FSM.Init(this);
    }
    private void Start()
    {

        FSM.Initialize(FSM.IdleState);

    }
    private void Update()
    {
        if (isRespawning || Time.timeScale == 0f)
        {
            return;
        }

        FSM.currentState.LogicUpdate();

        CheckForInteractInput();

        Combat.SetAttackCenterPosition(Anim.isFacingRight);
    }

    private void FixedUpdate()
    {
        if (isRespawning)
        {
            return;
        }

        FSM.currentState.PhysicsUpdate();
    }
    #region Application Functions
    private void CheckForInteractInput()
    {
        if (dialogueManager.hasDialogueStarted)
        {
            return;
        }
        if (Input.InteractInputPressed && Radar.InteractableRadar.nearestInteractable == null)
        {
            Input.UseInteractInput();
            //Debug.Log("il n'y a pas d'interactable");
            return;

        }
        else if (Input.InteractInputPressed && Radar.InteractableRadar.nearestInteractable.CanInteract)
        {
            Input.UseInteractInput();
            Radar.InteractableRadar.nearestInteractable.Interact();
        }
    }
    public void PausePlayer()
    {
        Movement.SetVelocityZero();
        Movement.CanSetVelocity = false;
        Anim.canFlipX = false;
        FSM.canChangeState = false;
    }

    public void ResumePlayer()
    {
        Movement.CanSetVelocity = true;
        Anim.canFlipX = true;
        FSM.canChangeState = true;
    }

    public void RespawnPlayer()
    {
        if (!isRespawning)
        {
            StartCoroutine(RespawnCoroutine());
        }
    }

    private IEnumerator RespawnCoroutine()
    {
        isRespawning = true;

        PausePlayer();

        Movement.RB.simulated = false;

        yield return sceneLoaderRadar.ResetScenes();

        GameObject spawnPoint = GameObject.Find("SpawnPoint");

        if (spawnPoint == null)
        {
            Debug.LogError("SpawnPoint introuvable.");

            Movement.RB.simulated = true;
            ResumePlayer();
            isRespawning = false;

            yield break;
        }

        transform.position = spawnPoint.transform.position;

        Movement.RB.velocity = Vector2.zero;
        Movement.RB.angularVelocity = 0f;

        Levitation.StopLevitation();

        Movement.gravity.SetGravMultiplier(Data.DefaultGrav);
        Movement.gravity.SetGravity();

        ResumePlayer();

        FSM.ChangeState(FSM.IdleState);

        Movement.RB.simulated = true;

        isRespawning = false;
    }

    public void ResetPlayer()
    {
        FSM.ChangeState(FSM.IdleState);

        Health.ResetHealth();
        Levitation.StopLevitation();
        Wind.ResetWind();
        Input.ResetInputs();

        Movement.SetVelocityZero();
        Movement.RB.angularVelocity = 0f;
    }
    #endregion
}
