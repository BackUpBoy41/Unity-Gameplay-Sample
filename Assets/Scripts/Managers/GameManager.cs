using UnityEngine;
using UnityEngine.InputSystem;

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
    private bool hasNavigatedDialogue;
    private void Update()
    {
        if (dialogueManager.hasDialogueStarted)
        {
            CheckForNavigateInDialogue();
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
}