using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    [Header("Quick Menus")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private ToolInventory toolInventory;

    [Header("HUD")]
    [SerializeField] private Screen[] hud;

    [Header("Pause Menu")]
    [SerializeField] private PauseScreen pauseMenu;

    [SerializeField] private GameManagerData gameManagerData;


    public bool IsInventoryOpen => inventory.isScreenOpened;
    public bool IsToolInventoryOpen => toolInventory.isScreenOpened;
    public bool isPauseMenuOpen => pauseMenu.isScreenOpened;

    #region Quick Menus

    public void ToggleInventory()
    {
        ToggleScreen(inventory);
    }

    public void ToggleToolInventory()
    {
        ToggleScreen(toolInventory);
    }

    public void NavigateInventory(Vector2 input)
    {
        inventory.MoveIndex(input);
    }
    public void NavigatePauseMenu(int direction)
    {
        pauseMenu.MoveIndex(direction);
    }
    #endregion

    #region HUD

    public void OpenHUD()
    {
        foreach (Screen screen in hud)
        {
            OpenScreen(screen);
        }
    }

    public void CloseHUD()
    {
        foreach (Screen screen in hud)
        {
            CloseScreen(screen);
        }
    }

    #endregion

    #region PauseMenu 
    //ToT
    public void TogglePauseMenu()
    {
        //Debug.Log("le toggle Pause appelé");
        ToggleScreen(pauseMenu);
    }
    #endregion

    #region Screen Operations

    private void OpenScreen(Screen screen)
    {
        screen.Open();
    }

    private void CloseScreen(Screen screen)
    {
        screen.Close();
    }

    private void ToggleScreen(Screen screen)
    {
        if (screen.isScreenOpened)
            CloseScreen(screen);
        else
            OpenScreen(screen);
    }
    public void ValidatePauseSelection()
    {
        pauseMenu.ValidateSelection();
    }

    #endregion
}
