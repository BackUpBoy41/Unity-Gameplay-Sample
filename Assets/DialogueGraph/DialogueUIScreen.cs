using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogueUIScreen : MonoBehaviour
{
    public GameObject Screen;

    [SerializeField] private TMP_Text text;
    [SerializeField] private GameObject[] choiceButtons;
    [SerializeField] private GameEvent dialogueChoiceSelected; 
    [SerializeField] private Transform choiceSelector;

    private int[] availableChoices;
    private Vector3 selectorOffset;

    private void Awake()
    {
        selectorOffset = choiceSelector.localPosition
            - choiceButtons[0].transform.localPosition;
    }

    private int selectedChoiceIndex;
    public void ShowUp()
    {
        Screen.SetActive(true);
    }

    public void Display(string DialogueText)
    {
        HideChoices();
        text.text = DialogueText;
    }

    public void Hide()
    {
        HideChoices();
        Screen.SetActive(false);
    }
    public void ShowChoices(int[] choiceNumbers)
    {
        HideChoices();

        availableChoices = choiceNumbers;
        selectedChoiceIndex = 0;

        foreach (int choiceNumber in choiceNumbers)
        {
            if (choiceNumber > 0 && choiceNumber <= choiceButtons.Length)
            {
                choiceButtons[choiceNumber - 1].SetActive(true);
            }
        }

        choiceSelector.gameObject.SetActive(true);
        UpdateChoiceSelector();
    }
    public void HideChoices()
    {
        foreach (GameObject button in choiceButtons)
        {
            button.SetActive(false);
        }

        choiceSelector.gameObject.SetActive(false);
        availableChoices = null;
    }

    public void SelectChoice(int choiceNumber)
    {
        dialogueChoiceSelected.RaiseWithInt(choiceNumber);
    }

    private void UpdateChoiceSelector()
    {
        int buttonIndex = availableChoices[selectedChoiceIndex] - 1;

        choiceSelector.localPosition =
            choiceButtons[buttonIndex].transform.localPosition
            + selectorOffset;
    }
    public void MoveChoiceIndex(int direction)
    {
        if (availableChoices == null || availableChoices.Length == 0)
            return;

        selectedChoiceIndex = Mathf.Clamp(
            selectedChoiceIndex + direction,
            0,
            availableChoices.Length - 1
        );

        UpdateChoiceSelector();
    }

    public void ConfirmChoice()
    {
        if (availableChoices == null || availableChoices.Length == 0)
            return;

        SelectChoice(availableChoices[selectedChoiceIndex]);
    }
}