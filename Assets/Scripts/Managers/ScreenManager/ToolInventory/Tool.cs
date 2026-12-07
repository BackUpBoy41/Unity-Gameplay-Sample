using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tool 
{
    public bool isLock { get; private set; } = true;

    public void Unlock()
    {
        isLock = false;
    }

    public virtual void UseTool(PlayerScript player)
    {
        
    }
}
