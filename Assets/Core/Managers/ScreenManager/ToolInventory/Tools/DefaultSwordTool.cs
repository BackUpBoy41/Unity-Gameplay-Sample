using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DefaultSword : Tool
{
    public override void UseTool(PlayerScript player)
    {        
        if (player.FSM.AttackState.canAbility)
        {
            player.FSM.ChangeState(player.FSM.AttackState);
        }
    }
}
