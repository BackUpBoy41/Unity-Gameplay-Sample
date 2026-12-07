using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class QuickMenu : Screen
{
    [field:SerializeField] public int Index { get; protected set; }
    public override void Close() { }
    public override void Open() { }
    public virtual void MoveIndex(int Index) { }
    public virtual void MoveIndex(Vector2 NavigationInput) { }
    public virtual void UpdateSelectedSlotIndex() { }
}
