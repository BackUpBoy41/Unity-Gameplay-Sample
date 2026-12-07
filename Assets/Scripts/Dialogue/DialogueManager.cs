using JetBrains.Annotations;
using System.Linq;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public Dialogue currentDialogue;
    public DialogueUIScreen DialogueScreen;
    [field: SerializeField] public DialogueNodeData currentNode;
    public bool hasDialogueStarted = false;


    public void StartDialogue(Dialogue dialogue)
    {
        DialogueScreen.ShowUp();
        currentDialogue = dialogue;
        currentNode = dialogue.NodeDatas[0]; // On commence à partir du premier nœud
        string dialogueText = currentNode.DialogueText.ToString();
        DialogueScreen.Display(dialogueText);
    }

    public void NextDialogue()
    {
        
        var nextLink = currentDialogue.LinkDatas.FirstOrDefault(link => link.BaseNodeGUID == currentNode.GUID);

       
        if (nextLink == null)
        {
            EndDialogue();
            return;
        }

        
        var targetNode = currentDialogue.NodeDatas.FirstOrDefault(data => data.GUID == nextLink.TargtetNodeGUID);

        
        if (targetNode != null)
        {
            currentNode = targetNode;
            string dialogueText = currentNode.DialogueText.ToString();
            DialogueScreen.Display(dialogueText);
        }

    }

    public void EndDialogue()
    {
        DialogueScreen.Hide();
        hasDialogueStarted = false;
    }

}