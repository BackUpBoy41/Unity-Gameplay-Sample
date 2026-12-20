using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RadarComponent : MonoBehaviour
{
    public PlayerScript player { get; private set; }

    [SerializeField] private Transform GroundCheck;
    [SerializeField] private float groundCheckRadius;
    [SerializeField] private LayerMask whatIsGround;

    [field: SerializeField] public InteractableRadar InteractableRadar;


    public void Init(PlayerScript player)
    {
        this.player = player;
    }

    public bool OnGround => Physics2D.OverlapCircle(GroundCheck.position, groundCheckRadius, whatIsGround);
   
    private void OnDrawGizmos()
    {

        Gizmos.color = OnGround ? Color.green : Color.red;
        Gizmos.DrawWireSphere(GroundCheck.position, groundCheckRadius);

    }
}
