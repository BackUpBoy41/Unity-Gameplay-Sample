using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementComponent : MonoBehaviour
{
    [field:SerializeField] public Rigidbody2D RB { get; private set; }

    public PlayerGravity gravity { get; private set; }

    [field:SerializeField] public bool CanSetVelocity { get; set; }
    [field:SerializeField] public Vector2 CurrentVelocity { get; private set; }
    private Vector2 workspace;

    public void Init(PlayerScript player)
    {
        CanSetVelocity = true;
        gravity = new PlayerGravity(player);    
    }

    private void Update()
    {
        CurrentVelocity = RB.velocity;
    }

    #region Set Velocity Functions

    public void SetVelocityZero()
    {
        workspace = Vector2.zero;        
        SetFinalVelocity();
    }

    public void SetVelocity(float velocityX, float velocityY) 
    {
        workspace.Set(velocityX, velocityY);
        SetFinalVelocity();
    }
    public void SetVelocityX(float velocity)
    {
        workspace.Set(velocity, CurrentVelocity.y);
        SetFinalVelocity();
    }

    public void SetVelocityY(float velocity)
    {
        workspace.Set(CurrentVelocity.x, velocity);
        SetFinalVelocity();
    }

    private void SetFinalVelocity()
    {
        if (CanSetVelocity)
        {
            RB.velocity = workspace;
            CurrentVelocity = workspace;
        }
    }
    #endregion
    

}
