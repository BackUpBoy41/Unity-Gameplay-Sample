using UnityEngine;
using UnityEngine.UI;

public class PauseScreen : Screen
{
    public GameObject PauseMenu;

    [SerializeField] private GameObject pauseMenuScreen;
    [SerializeField] private GameObject tutorialMenu;
    [SerializeField] private Button tutorialReturnButton;
    private bool isTutorialOpen;
    [SerializeField] private RectTransform selector;
    [SerializeField] private Vector2 selectorPadding = new Vector2(10, 5);
    [SerializeField] private Button[] buttons;
    [SerializeField] private Vector3 selectorOffset;
    [SerializeField] private GameEvent SelectedSchemeForTutorialKeys;
    [SerializeField] private PlayerInputHandler Input;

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
    public void CloseTutorial()
    {
        isTutorialOpen = false;
        tutorialMenu.SetActive(false);
        pauseMenuScreen.SetActive(true);
        UpdateSelector();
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
        PlaceSelector(buttons[selectedIndex]);
    }

    public void ValidateSelection()
    {
        if (isTutorialOpen)
        {
            CloseTutorial();
            return;
        }

        buttons[selectedIndex].onClick.Invoke();
    }

    public void OpenTutorial()
    {
        isTutorialOpen = true;
        pauseMenuScreen.SetActive(false);
        tutorialMenu.SetActive(true);
        PlaceSelector(tutorialReturnButton);
        SelectedSchemeForTutorialKeys.RaiseWithString(Input.playerInput.currentControlScheme);
    }
    private void PlaceSelector(Button button)
    {
        RectTransform target = (RectTransform)button.transform;

        selector.position = target.TransformPoint(
            (Vector3)target.rect.center + selectorOffset
        );

        selector.gameObject.SetActive(true);
    }
}