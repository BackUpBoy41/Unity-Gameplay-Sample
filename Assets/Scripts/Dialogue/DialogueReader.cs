using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueReader : MonoBehaviour
{
    public DialogueManager dialogueManager;
    public Dialogue Dialogue;
   
    public void PlayDialogue()
    {
        PlayDialogue(Dialogue);
    }
    public void PlayDialogue(Dialogue dialogue)
    {
        if (!dialogueManager.hasDialogueStarted)
        {
            dialogueManager.hasDialogueStarted = true;
            dialogueManager.StartDialogue(dialogue);
        }
        else if (dialogueManager.IsWaitingForChoice)
        {
            dialogueManager.DialogueScreen.ConfirmChoice();
        }
        else
        {
            dialogueManager.NextDialogue();
        }
    }
}
