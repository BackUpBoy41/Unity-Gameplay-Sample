using UnityEngine;

public class BasicNPC : MonoBehaviour, IInteractable
{
    [field: SerializeField]
    public DialogueReader dialogueReader { get; private set; }
    [SerializeField] private GameObject Displayer;
    [SerializeField] private bool canInteract = false;
    [SerializeField] private Inventory inventory;
    [SerializeField] private ItemData appleData;
    [SerializeField] private QuestManager questManager;

    [Header("Quest Dialogues")]
    [SerializeField] private Dialogue introductionDialogue;
    [SerializeField] private Dialogue hintDialogue;
    [SerializeField] private Dialogue[] progressionDialogues;
    [SerializeField] private Dialogue completionDialogue;
    [SerializeField] private Dialogue postQuestDialogue;

    private Dialogue currentDialogue;

    public bool CanInteract
    {
        get => canInteract;
        set => canInteract = value;
    }

    public void Interact()
    {
        if (dialogueReader.dialogueManager.hasDialogueStarted)
        {
            return;
        }

        UpdateCurrentDialogue();
        dialogueReader.PlayDialogue(currentDialogue);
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

    public int CheckForApple()
    {
        return inventory.CountItems(appleData);
    }
    public bool CanGiveApple()
    {
        return questManager.State == QuestState.InProgress
            && CheckForApple() > 0;
    }
    public void GiveApple()
    {
        if (!CanGiveApple())
            return;

        int givenApples = inventory.RemoveItems(
            appleData, CheckForApple());

        questManager.UpdateProgress(givenApples);
    }
    private void UpdateCurrentDialogue()
    {
        switch (questManager.State)
        {
            case QuestState.NotStarted:
                currentDialogue = introductionDialogue;
                break;

            case QuestState.InProgress:
                if (!CanGiveApple())
                {
                    currentDialogue = hintDialogue;
                    break;
                }

                int futureProgress = questManager.GivenApples
                    + CheckForApple();

                if (futureProgress >= questManager.RequiredApples)
                {
                    currentDialogue = completionDialogue;
                }
                else
                {
                    currentDialogue = progressionDialogues[futureProgress - 1];
                }
                break;

            case QuestState.Completed:
                currentDialogue = postQuestDialogue;
                break;
        }
    }
    public void OnDialogueEnded()
    {
        if (currentDialogue == null)
            return;

        if (currentDialogue == introductionDialogue)
        {
            questManager.StartQuest();
        }
        else if (CanGiveApple() && currentDialogue != hintDialogue)
        {
            GiveApple();
        }

        currentDialogue = null;
    }
}