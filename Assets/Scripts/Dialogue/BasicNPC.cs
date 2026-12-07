using UnityEngine;

public class BasicNPC : MonoBehaviour, IInteractable
{
    [field: SerializeField]
    public DialogueReader dialogueReader { get; private set; }

    [SerializeField] private GameObject Displayer;

    [SerializeField] private bool canInteract = false;

    public bool CanInteract
    {
        get => canInteract;
        set => canInteract = value;
    }

    public void Interact()
    {
        dialogueReader.PlayDialogue();
    }

    public void DisplayAsInteractable()
    {
        Displayer.SetActive(true);
        CanInteract = true;
    }

    public void StopDisplayingAsInteractable()
    {
        Displayer.SetActive(false);
        CanInteract = false;
    }
}