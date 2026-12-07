using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueReader : MonoBehaviour
{
    public DialogueManager dialogueManager;
    public Dialogue Dialogue;

    public void PlayDialogue()
    {
        if (!dialogueManager.hasDialogueStarted)
        {
            dialogueManager.hasDialogueStarted = true;
            dialogueManager.StartDialogue(Dialogue);

        }
        else
        {
            dialogueManager.NextDialogue();
        }
    }
}
