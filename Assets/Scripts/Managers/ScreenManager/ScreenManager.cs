using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    [Header("Quick Menus")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private ToolInventory toolInventory;

    [Header("HUD")]
    [SerializeField] private Screen[] hud;

    [SerializeField] private GameManagerData gameManagerData;

    public bool IsInventoryOpen => inventory.isScreenOpened;
    public bool IsToolInventoryOpen => toolInventory.isScreenOpened;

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

    #endregion
}