using UnityEngine;
using UnityEngine.UI;

public class StatusEffectUIManager : Screen
{
    [SerializeField] private Image venumStatusUI;
    [SerializeField] private Image[] VenumStackUI;
    [SerializeField] private GameObject PoisonUI;

    private int currentVenumStacks;
    private int currentPoisonStacks;

    private void Start()
    {
        Open();
    }

    public override void Open()
    {
        isScreenOpened = true;
        RefreshUI();
    }

    public override void Close()
    {
        isScreenOpened = false;
        RefreshUI();
    }

    public void UpdateVenumStackUI(int venumStackCounter)
    {
        currentVenumStacks = venumStackCounter;
        RefreshUI();
    }

    public void UpdatePoisonStackui(int poisonStackCounter)
    {
        currentPoisonStacks = poisonStackCounter;
        RefreshUI();
    }

    private void RefreshUI()
    {
        venumStatusUI.enabled =
            isScreenOpened && currentVenumStacks > 0;

        for (int i = 0; i < VenumStackUI.Length; i++)
        {
            VenumStackUI[i].enabled =
                isScreenOpened && currentVenumStacks > i;
        }

        PoisonUI.SetActive(
            isScreenOpened && currentPoisonStacks > 0
        );
    }
}