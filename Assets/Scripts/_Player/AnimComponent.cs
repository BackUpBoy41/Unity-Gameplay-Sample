using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class AnimComponent : MonoBehaviour 
{
    public PlayerScript player { get; private set; }

    [field: SerializeField] public Animator Animator { get; private set; }
    [field: SerializeField] public SpriteRenderer SlashRenderer { get; private set; }
    [field: SerializeField] public Sprite[] SlashSprites { get; private set; }
    [field: SerializeField] public Transform SlashCenter { get; private set; }

    public bool isFacingRight { get; private set; } = false;
    public bool canFlipX = true;

    public void Init(PlayerScript player)
    {
        this.player = player;
    }

    private void Awake()
    {
        isFacingRight = false;
       
    }

    private void Start()
    {
        SlashRenderer.enabled = false;
    }



    public void FlipXCheck(float moveXInput, Transform playerTransform)
    {
        if ((isFacingRight && moveXInput < -0.01f) | (!isFacingRight && moveXInput > 0.01f))
        {
            FlipX(playerTransform);
        }
    }

    public void FlipX(Transform playerTransform)
    {
        if (canFlipX)
        {

            isFacingRight = !isFacingRight;
            playerTransform.transform.localScale = new Vector3(-1 * playerTransform.localScale.x,
                                                                    playerTransform.localScale.y,
                                                                    playerTransform.localScale.z);
        }
        else
        {
            //Debug.Log("On ne peut pas FlipX");
        }
    }

    #region AnimEventHandler

    public void SetSlashPosition(string AttackPosition)
    {
        if (!isFacingRight && AttackPosition == "Default")
        {
            SlashCenter.position = new Vector2(player.transform.position.x - player.Data.SlashXOffset, player.transform.position.y + player.Data.SlashYOffset);
        }
        else if (isFacingRight && AttackPosition == "Default")
        {
            SlashCenter.position = new Vector2(player.transform.position.x + player.Data.SlashXOffset, player.transform.position.y + player.Data.SlashYOffset);
        }
        else if (AttackPosition == "Up")
        {
            SlashCenter.position = new Vector2(player.transform.position.x, player.transform.position.y + player.Data.SlashUpYOffset);

        }
    }

    public void PlaySlashAnim(string AttackPosition)
    {
        SetSlashPosition(AttackPosition);

        SlashRenderer.enabled = true;
        SlashRenderer.sprite = SlashSprites[0];

        player.Combat.DealDamage();
    }
    public void CirculateInSlashAnim()
    {
        SlashRenderer.sprite = SlashSprites[1];
    }
    public void PlaySlashUpAnim(string AttackPosition)
    {
        SetSlashPosition(AttackPosition);

        SlashRenderer.enabled = true;
        SlashRenderer.sprite = SlashSprites[2];

        player.Combat.DealDamage();
    }
    public void CirculateInSlashUpAnim()
    {
        SlashRenderer.sprite = SlashSprites[3];
    }

    public void StopSlashAnim()
    {
        SlashRenderer.enabled = false;
    }
    #endregion

}
