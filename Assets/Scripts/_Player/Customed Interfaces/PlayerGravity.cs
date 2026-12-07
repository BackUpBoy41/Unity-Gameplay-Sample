using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGravity : ICustomGravity
{
    private PlayerScript player;

    public PlayerGravity(PlayerScript player)
    {
        this.player = player;
    }

    public void SetGravity()
    {    
         Vector2 newGravity = new Vector2(0, (-2 * player.Data.JumpForce) / 1);
         player.Movement.RB.gravityScale = (newGravity.y / Physics2D.gravity.y) * player.Data.GravMultiplier;
        
    }
    public void SetGravMultiplier(float newGrav)
    {
        player.Data.GravMultiplier = newGrav;
    }

}
