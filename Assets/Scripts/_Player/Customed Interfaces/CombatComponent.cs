using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatComponent : MonoBehaviour
{
    private PlayerScript player;

    [field: SerializeField] public Transform AttackCenter { get; private set; }
    [SerializeField] private float AttackRadius;

    public void Init(PlayerScript player)
    {
        this.player = player;
    }
    public void SetAttackCenterPosition(bool isFacingRight)
    {
        if (!isFacingRight && player.Input.LMoveInput.y == 0)
        {
            AttackCenter.position = new Vector2(player.transform.position.x - 3, player.transform.position.y);
        }
        else if (isFacingRight && player.Input.LMoveInput.y == 0)
        {
            AttackCenter.position = new Vector2(player.transform.position.x + 3, player.transform.position.y);
        }
        else if ((!isFacingRight && player.Input.LMoveInput.y > 0.01f) | (isFacingRight && player.Input.LMoveInput.y > 0.01f))
        {
            AttackCenter.position = new Vector2(player.transform.position.x, player.transform.position.y + 3);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(AttackCenter.position, AttackRadius);
    }
}
