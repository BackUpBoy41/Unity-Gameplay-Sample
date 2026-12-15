using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;


public class Apple : Item
{
    private void Start()
    {
        QuestManager questManager = FindObjectOfType<QuestManager>();

        if (questManager != null && questManager.IsAppleCollected(GUID))
        {
            Destroy(gameObject);
        }
    }

}
