using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.VersionControl;
using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    [field:SerializeField] public QuickMenu[] QuickMenu { get; private set; } 
    [SerializeField] private GameManagerData gameManagerData;

    public void OpenScreen(int i)
    {
        QuickMenu[i].Open();
    }
    public void CloseScreen(int i)
    {
        QuickMenu[i].Close();
    }
    public void ToggleScreen(int i)
    {
        if (QuickMenu[i].isScreenOpened)
        {
            CloseScreen(i);        
        }
        else if (!QuickMenu[i].isScreenOpened)
        {
            OpenScreen(i);        
        }
            
    }

}
