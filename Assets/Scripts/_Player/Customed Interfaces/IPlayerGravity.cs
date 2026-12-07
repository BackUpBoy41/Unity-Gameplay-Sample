using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPlayerGravity : ICustomGravity
{
    void SetGravity(PlayerScript player);
    void SetGravmultiplier();
}
