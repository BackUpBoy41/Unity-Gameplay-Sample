using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimEvent : ICustomAnimEvent
{
    private PlayerScript player;
    private AnimComponent animComponent;
    [SerializeField] private Transform AttackCenter;
    public PlayerAnimEvent(PlayerScript player)
    {
        this.player = player;
        animComponent = player.Anim;
        AttackCenter = player.Combat.AttackCenter;
    }

    public void SetSlashPosition(string AttackPosition)
    {
        if (!animComponent.isFacingRight && AttackPosition == "Default")
        {
            animComponent.SlashCenter.position = new Vector2(player.transform.position.x - player.Data.SlashXOffset, player.transform.position.y + player.Data.SlashYOffset);
        }
        else if (animComponent.isFacingRight && AttackPosition == "Default")
        {
            animComponent.SlashCenter.position = new Vector2(player.transform.position.x + player.Data.SlashXOffset, player.transform.position.y + player.Data.SlashYOffset);
        }
        else if (AttackPosition == "Up")
        {
            animComponent.SlashCenter.position = new Vector2(player.transform.position.x, player.transform.position.y + player.Data.SlashUpYOffset);

        }
    }

    public void PlaySlashAnim(string AttackPosition)
    {
        SetSlashPosition(AttackPosition);

        animComponent.SlashRenderer.enabled = true;
        animComponent.SlashRenderer.sprite = animComponent.SlashSprites[0];
    }
    public void CirculateInSlashAnim()
    {
        animComponent.SlashRenderer.sprite = animComponent.SlashSprites[1];
    }
    public void PlaySlashUpAnim(string AttackPosition)
    {
        SetSlashPosition(AttackPosition);

        animComponent.SlashRenderer.enabled = true;
        animComponent.SlashRenderer.sprite = animComponent.SlashSprites[2];
    }
    public void CirculateInSlashUpAnim()
    {
        animComponent.SlashRenderer.sprite = animComponent.SlashSprites[3];
    }


    public void StopSlashAnim()
    {
        animComponent.SlashRenderer.enabled = false;
    }
}
