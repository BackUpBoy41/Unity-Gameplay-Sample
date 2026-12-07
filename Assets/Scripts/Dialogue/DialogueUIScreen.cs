using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;


public class DialogueUIScreen : MonoBehaviour
{
    public GameObject Screen;
    [SerializeField] private TMP_Text text;
    public void ShowUp()
    {
        Screen.SetActive(true);
    }
    public void Display(string DialogueText)
    {
        text.text = DialogueText;
    }
    public void Hide()
    {
        Screen.SetActive(false);
    }
}