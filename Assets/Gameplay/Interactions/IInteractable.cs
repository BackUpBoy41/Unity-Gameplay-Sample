using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IInteractable
{
    bool CanInteract { get; set; }
    void Interact();
    void DisplayAsInteractable();
    void StopDisplayingAsInteractable();
}
