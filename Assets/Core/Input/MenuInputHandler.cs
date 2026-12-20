using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MenuInputHandler : MonoBehaviour
{
    public Vector2 NavigateInInventoryInput { get; private set; }
   
    public void OnMoveInInventoryInput(InputAction.CallbackContext context)
    {
        NavigateInInventoryInput = context.ReadValue<Vector2>();
    }



}
