using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickAxeTool : Tool
{
    public override void UseTool(PlayerScript player)
    {
        player.FSM.ChangeState(player.FSM.MiningState);
    }
}
