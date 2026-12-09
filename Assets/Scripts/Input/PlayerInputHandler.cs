using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class PlayerInputHandler : MonoBehaviour
{
    [field:SerializeField] public PlayerInput playerInput { get; private set; }

    public Vector2 LMoveInput { get; private set; }
    public Vector2 RMoveInput { get; private set; }
    public bool JumpInputPressed { get; private set; } = false;
    [field:SerializeField] public bool ToolInputPressed { get; private set; }
    public bool InteractInputPressed { get; private set; }
    public bool InventoryInputPressed;
    public bool ToolInventoryInputPressed;
    public bool DropInputPressed { get; private set; }
    public bool CrouchInputPressed { get; private set; }
    private ButtonControl toolInventoryButton;

    private void Start()
    {
        playerInput.SwitchCurrentActionMap("Gameplay");

    }
    private void Update()
    {
        CheckForInventoryInputReleased();
    }


    public void OnMoveInput(InputAction.CallbackContext context)
    {
        LMoveInput = context.ReadValue<Vector2>();
    }
    public void OnJumpInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            JumpInputPressed = true;
        }
        if (context.canceled)
        {
            JumpInputPressed = false;
        }
    }

    public void OnToolInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            ToolInputPressed = true;
        }
    }
    public void UseToolInput()
    {
        ToolInputPressed = false;
    }

    public void OnInteractInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            InteractInputPressed = true;
        }
    }
    public void UseInteractInput()
    {
        InteractInputPressed = false;
    }

    public void OnInventoryInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            InventoryInputPressed = true;
        }
    }
    public void UseInventoryInput()
    {
        InventoryInputPressed = false;
    }
    public void OnNavigateInInventoryInput(InputAction.CallbackContext context)
    {
        RMoveInput = context.ReadValue<Vector2>();
    }

    public void OnNavigateInToolInventoryInput(InputAction.CallbackContext context)
    {
        RMoveInput = context.ReadValue<Vector2>();
        //Debug.Log("vector 2 : " + RMoveInput);
    }
    public void OnOpenToolInventoryInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            toolInventoryButton = context.control as ButtonControl;
            ToolInventoryInputPressed = true;
        }
    }

    private void CheckForInventoryInputReleased()
    {
        if (!ToolInventoryInputPressed)
            return;

        if (toolInventoryButton == null || !toolInventoryButton.isPressed)
        {
            ToolInventoryInputPressed = false;
            toolInventoryButton = null;
        }
    }
    public void OnDropInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            DropInputPressed = true;
        }
    }

    public void UseDropInput()
    {
        DropInputPressed = false;
    }
    public void OnCrouchInput(InputAction.CallbackContext context)
    {
        if (context.started)
            CrouchInputPressed = true;

        if (context.canceled)
            CrouchInputPressed = false;
    }
}
