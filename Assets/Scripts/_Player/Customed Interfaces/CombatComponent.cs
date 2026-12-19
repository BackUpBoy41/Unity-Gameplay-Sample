using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatComponent : MonoBehaviour
{
    private PlayerScript player;

    [field: SerializeField] public Transform AttackCenter { get; private set; }
    [SerializeField] private float AttackRadius;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private int attackDamage = 10;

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
    public void DealDamage()
    {
        Collider2D[] targets = Physics2D.OverlapCircleAll(
            AttackCenter.position,
            AttackRadius,
            enemyLayer);
        HashSet<MeleeDamageable> hitTargets = new HashSet<MeleeDamageable>();

        foreach (Collider2D target in targets)
        {
            Debug.Log(target);
            MeleeDamageable damageable = target.GetComponentInChildren<MeleeDamageable>();
            //Debug.Log(damageable);

            if (damageable != null && hitTargets.Add(damageable))
            {
                damageable.GetHit(attackDamage, player.Movement.RB);
            }
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(AttackCenter.position, AttackRadius);
    }
}
