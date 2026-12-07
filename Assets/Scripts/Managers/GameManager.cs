using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [field: SerializeField] public PlayerScript player { get; private set; }

    [field: SerializeField] public GameManagerData Data { get; private set; }

    [field: SerializeField] public ScreenManager SM { get; private set; }

    [field: SerializeField] public PlayerInputHandler Input { get; private set; }

    private void Update()
    {
        CheckForToggleInventoryInput();
        CheckForToggleToolInventoryInput();
        CheckForNavigateInInventory();

       
    }

    private void CheckForNavigateInInventory()
    {
        if (SM.QuickMenu[0].isScreenOpened)
        {
            if (Input.RMoveInput != Vector2.zero)
            {
                NavigateInInventory();
            }
        }
    }

    private void NavigateInInventory()
    {
        SM.QuickMenu[0].MoveIndex(Input.RMoveInput);

    }

    private void CheckForToggleInventoryInput()
    {
        if (Input.InventoryInputPressed && !SM.QuickMenu[0].isScreenOpened)
        {
            Input.UseInventoryInput();
            SM.ToggleScreen(0);
            Input.playerInput.SwitchCurrentActionMap("Inventory");
        }
        else if (Input.InventoryInputPressed && SM.QuickMenu[0].isScreenOpened)
        {
            Input.UseInventoryInput();
            SM.ToggleScreen(0);
            Input.playerInput.SwitchCurrentActionMap("Gameplay");
        }
    }
    private void CheckForToggleToolInventoryInput()
    {
        if (Input.ToolInventoryInputPressed && !SM.QuickMenu[1].isScreenOpened)
        {
            Input.playerInput.SwitchCurrentActionMap("ToolInventory");
            SM.ToggleScreen(1);
        }
        if (!Input.ToolInventoryInputPressed && SM.QuickMenu[1].isScreenOpened)
        {
            Input.playerInput.SwitchCurrentActionMap("Gameplay");
            SM.ToggleScreen(1);
        }
        //l'input est reset dans InputManager pour éviter les problèmes d'annulation d'input de unity lors du changement d'actionMap
    }
}
