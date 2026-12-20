using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Treasure : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject Displayer;
    [SerializeField] private TreasureData Data;
    [field: SerializeField] private bool canInteract = false;
    public bool CanInteract { get => canInteract; set => canInteract = value;  }

    public void Interact()
    {
    }
    public void DisplayAsInteractable()
    {
        Displayer.SetActive(true);   
        CanInteract = true;
    }
    public void StopDisplayingAsInteractable()
    {
        Displayer.SetActive(false);
        canInteract = false;
    }
}
