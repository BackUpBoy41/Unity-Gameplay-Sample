using UnityEngine;
using UnityEngine.UI;

public class PauseScreen : Screen
{
    public GameObject PauseMenu;

    [SerializeField] private GameObject pauseMenuScreen;
    [SerializeField] private GameObject tutorialMenu;
    [SerializeField] private Button tutorialReturnButton;
    private bool isTutorialOpen;

    [SerializeField] private Transform selector;
    [SerializeField] private Button[] buttons;
    [SerializeField] private Vector3 selectorOffset;
    private int selectedIndex;

    public override void Open()
    {
        isScreenOpened = true;
        isTutorialOpen = false;
        PauseMenu.SetActive(true);
        pauseMenuScreen.SetActive(true);
        tutorialMenu.SetActive(false);
        selectedIndex = 0;
        UpdateSelector();
    }

    public override void Close()
    {
        isScreenOpened = false;
        isTutorialOpen = false;
        PauseMenu.SetActive(false);
        selector.gameObject.SetActive(false);
    }

    public void MoveIndex(int direction)
    {
        if (isTutorialOpen)
        {
            return;
        }

        selectedIndex = (selectedIndex + direction + buttons.Length) % buttons.Length;
        UpdateSelector();
    }

    private void UpdateSelector()
    {
        selector.position = buttons[selectedIndex].transform.position + selectorOffset;
        selector.gameObject.SetActive(true);
    }

    public void ValidateSelection()
    {
        if (isTutorialOpen)
        {
            tutorialReturnButton.onClick.Invoke();
            return;
        }

        buttons[selectedIndex].onClick.Invoke();
    }

    public void OpenTutorial()
    {
        isTutorialOpen = true;
        pauseMenuScreen.SetActive(false);
        tutorialMenu.SetActive(true);
        selector.position = tutorialReturnButton.transform.position + selectorOffset;
    }
}