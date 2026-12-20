using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : Screen
{
    [SerializeField] private Image[] heartUI;

    public override void Open()
    {
        isScreenOpened = true;
    }
    public override void Close()
    {

        isScreenOpened = false;
    }


    public void UpdateHealthUI(int health)
    {
        for(int i = 0; i < heartUI.Length; i++)
        {
            if(health > i)
            {
                heartUI[i].color = Color.white;
            }
            else if(health <= i)
            {
                heartUI[i].color = Color.black;
            }
        }
    }
}
