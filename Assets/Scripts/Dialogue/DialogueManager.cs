using JetBrains.Annotations;
using System.Linq;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public Dialogue currentDialogue;
    public DialogueUIScreen DialogueScreen;
    [field: SerializeField] public DialogueNodeData currentNode;
    public bool hasDialogueStarted = false;
    [SerializeField] private GameEvent dialogueStarted;
    [SerializeField] private GameEvent dialogueEnded;
    public bool IsWaitingForChoice => hasDialogueStarted && currentDialogue.LinkDatas.Count(link => link.BaseNodeGUID == currentNode.GUID) > 1;

    public void StartDialogue(Dialogue dialogue)
    {
        hasDialogueStarted = true;

        DialogueScreen.ShowUp();

        currentDialogue = dialogue;
        currentNode = dialogue.NodeDatas.FirstOrDefault(node =>
        !dialogue.LinkDatas.Any(link =>
        link.TargtetNodeGUID == node.GUID &&
        dialogue.NodeDatas.Any(source => source.GUID == link.BaseNodeGUID)
    )
);

        DisplayCurrentNode();

        dialogueStarted?.Raise();
    }

    public void NextDialogue(int choiceNumber = 1)
    {
        if (!hasDialogueStarted)
            return;

        var nextLinks = currentDialogue.LinkDatas
            .Where(link => link.BaseNodeGUID == currentNode.GUID)
            .ToList();

        if (nextLinks.Count == 0)
        {
            EndDialogue();
            return;
        }

        var selectedLink = nextLinks.FirstOrDefault(link =>
            link.PortName == $"Choice {choiceNumber}");

        if (selectedLink == null)
            return;

        var targetNode = currentDialogue.NodeDatas
            .FirstOrDefault(node =>
                node.GUID == selectedLink.TargtetNodeGUID);

        if (targetNode == null)
            return;

        currentNode = targetNode;
        DisplayCurrentNode();
    }
    private void DisplayCurrentNode()
    {
        DialogueScreen.Display(currentNode.DialogueText);

        var choices = currentDialogue.LinkDatas
            .Where(link => link.BaseNodeGUID == currentNode.GUID)
            .ToList();

        if (choices.Count > 1)
        {
            int[] choiceNumbers = choices
                .Select(link => int.Parse(
                    link.PortName.Replace("Choice ", "")))
                .ToArray();

            DialogueScreen.ShowChoices(choiceNumbers);
        }
    }
    public void EndDialogue()
    {
        DialogueScreen.Hide();
        hasDialogueStarted = false;

        dialogueEnded?.Raise();
    }

}