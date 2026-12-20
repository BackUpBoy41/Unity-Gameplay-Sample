using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [field: SerializeField]
    public PlayerScript player { get; private set; }

    [field: SerializeField]
    public GameManagerData Data { get; private set; }

    [field: SerializeField]
    public ScreenManager SM { get; private set; }

    [field: SerializeField]
    public PlayerInputHandler Input { get; private set; }

    [SerializeField] private GameEvent OnDropItem;
    [SerializeField] private float dropDistance = 2f;

    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private Dialogue introductionDialogue;
    [SerializeField] private Dialogue deathDialogue;
    private bool hasNavigatedDialogue;
    [SerializeField] private BasicNPC NPC;

    public bool IsRespawning { get; private set; }
    [SerializeField] private Transform spawnPoint;

    private bool hasNavigatedPause;


    private void Update()
    {
        if (IsRespawning)
        {
            return;
        }
        if (SM.isPauseMenuOpen)
        {
            CheckForNavigateInPause();
            CheckForValidateInPause();
            return;
        }
        CheckForTogglePauseInput();

        if (SM.isPauseMenuOpen)
        {
            CheckForNavigateInPause();
            return;
        }

        hasNavigatedPause = false;
        if (dialogueManager.hasDialogueStarted)
        {
            CheckForNavigateInDialogue();
            CheckForValidateInDialogue();
            return;
        }
        hasNavigatedDialogue = false;

        CheckForToggleInventoryInput();
        CheckForToggleToolInventoryInput();
        CheckForNavigateInInventory();
        CheckForDropInput();
    }

    private void CheckForNavigateInInventory()
    {
        if (SM.IsInventoryOpen)
        {
            if (Input.RMoveInput != Vector2.zero)
            {
                SM.NavigateInventory(Input.RMoveInput);
            }
        }
    }

    private void CheckForToggleInventoryInput()
    {
        if (Input.InventoryInputPressed && !SM.IsInventoryOpen)
        {
            Input.UseInventoryInput();

            SM.ToggleInventory();

            Input.playerInput.SwitchCurrentActionMap("Inventory");
        }
        else if (Input.InventoryInputPressed && SM.IsInventoryOpen)
        {
            Input.UseInventoryInput();

            SM.ToggleInventory();

            Input.playerInput.SwitchCurrentActionMap("Gameplay");
        }
    }

    private void CheckForToggleToolInventoryInput()
    {
        if (Input.ToolInventoryInputPressed && !SM.IsToolInventoryOpen)
        {
            Input.playerInput.SwitchCurrentActionMap("ToolInventory");

            SM.ToggleToolInventory();
        }

        if (!Input.ToolInventoryInputPressed && SM.IsToolInventoryOpen)
        {
            Input.playerInput.SwitchCurrentActionMap("Gameplay");

            SM.ToggleToolInventory();
        }

        // L'input est reset dans InputManager pour éviter
        // les problèmes d'annulation d'input lors du changement d'ActionMap.
    }

    private void CheckForTogglePauseInput()
    {
        if (Input.PauseInputPressed != SM.isPauseMenuOpen)
        {
            Time.timeScale = SM.isPauseMenuOpen ? 1f : 0f;
            SM.TogglePauseMenu();
            Input.playerInput.SwitchCurrentActionMap(SM.isPauseMenuOpen ? "Inventory" : "Gameplay");
        }
    }

    private void CheckForDropInput()
    {
        if (!Input.DropInputPressed)
            return;

        Input.UseDropInput();

        if (!SM.IsInventoryOpen)
            return;

        float direction = player.Anim.isFacingRight ? 1f : -1f;

        Vector3 dropPosition = player.transform.position
            + new Vector3(direction * dropDistance, 0f, 0f);

        OnDropItem.RaiseWithVector3(dropPosition);
    }

    private void CheckForNavigateInDialogue()
    {
        if (!dialogueManager.IsWaitingForChoice)
        {
            hasNavigatedDialogue = false;
            return;
        }

        float verticalInput = Input.LMoveInput.y;

        if (Mathf.Abs(verticalInput) < 0.5f)
        {
            hasNavigatedDialogue = false;
            return;
        }

        if (hasNavigatedDialogue)
            return;

        int direction = verticalInput > 0 ? -1 : 1;

        dialogueManager.DialogueScreen.MoveChoiceIndex(direction);

        hasNavigatedDialogue = true;
    }

    public void RespawnPlayer()
    {
        if (!IsRespawning)
        {
            StartCoroutine(RespawnCoroutine(true));
        }
    }

    private IEnumerator RespawnCoroutine(bool hasDied)
    {
        IsRespawning = true;

        player.PausePlayer();

        Input.playerInput.DeactivateInput();

        player.Movement.RB.simulated = false;

        if (!SceneManager.GetSceneByName("StartingZone").isLoaded)
        {
            yield return SceneManager.LoadSceneAsync("StartingZone", LoadSceneMode.Additive);
        }


        if (spawnPoint == null)
        {
            Debug.LogError("SpawnPoint introuvable.");
            player.Movement.RB.simulated = true;
            player.ResumePlayer();
            Input.playerInput.ActivateInput();
            IsRespawning = false;
            yield break;
        }

        player.transform.position = spawnPoint.transform.position;

        for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
        {
            Scene scene = SceneManager.GetSceneAt(i);

            if (scene.name != "InGame" && scene.name != "StartingZone")
            {
                yield return SceneManager.UnloadSceneAsync(scene);
            }
        }

        player.ResumePlayer();
        player.ResetPlayer();

        player.Movement.RB.simulated = true;

        if (hasDied)
        {
            yield return new WaitForSeconds(0.6f);
            dialogueManager.StartDialogue(deathDialogue);
        }

        Input.playerInput.ActivateInput();
        Input.playerInput.SwitchCurrentActionMap("Gameplay");

        IsRespawning = false;
    }

    public void ResumeGame()
    {
        if (SM.isPauseMenuOpen)
        {
            SM.TogglePauseMenu();
        }
     

        Input.ResetPauseInput();
        Time.timeScale = 1f;
        Input.playerInput.SwitchCurrentActionMap("Gameplay");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("InGame", LoadSceneMode.Single);
    }

    public void ReturnToSpawn()
    {
        ResumeGame();

        if (!IsRespawning)
        {
            StartCoroutine(RespawnCoroutine(false));
        }
    }

    private void CheckForNavigateInPause()
    {
        float verticalInput = Input.RMoveInput.y;

        if (Mathf.Abs(verticalInput) < 0.5f)
        {
            hasNavigatedPause = false;
            return;
        }

        if (hasNavigatedPause)
        {
            return;
        }

        int direction = verticalInput > 0 ? -1 : 1;

        SM.NavigatePauseMenu(direction);

        hasNavigatedPause = true;
    }
    private void CheckForValidateInPause()
    {
        if (Input.DropInputPressed)
        {
            Input.UseDropInput();
            SM.ValidatePauseSelection();
        }
    }
    private IEnumerator Start()
    {
        if (!SceneManager.GetSceneByName("StartingZone").isLoaded)
        {
            player.PausePlayer();
            player.Movement.RB.simulated = false;

            yield return SceneManager.LoadSceneAsync(
                "StartingZone", LoadSceneMode.Additive);

            player.Movement.RB.simulated = true;
            player.ResumePlayer();
        }

        yield return new WaitForSeconds(0.6f);
        NPC.Interact();
    }
    private void CheckForValidateInDialogue()
    {
        if (!Input.InteractInputPressed)
        {
            return;
        }

        Input.UseInteractInput();

        if (dialogueManager.IsWaitingForChoice)
        {
            dialogueManager.DialogueScreen.ConfirmChoice();
        }
        else
        {
            dialogueManager.NextDialogue();
        }
    }
}