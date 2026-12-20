using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class BulletAnimEventHandler : MonoBehaviour
{
    [SerializeField] private Collider2D BulletCollider;
    [SerializeField] private Animator anim;
    [SerializeField] private BugData ShootingBeeData;
    [SerializeField] private Rigidbody2D ShootingBee;
    [SerializeField] private Rigidbody2D bulletrb;
    
    public void Initialization(Rigidbody2D shootingBee)
    {
        ShootingBee = shootingBee.GetComponent<Rigidbody2D>();
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Debug.Log("Bullet collision with: " + collision.gameObject.name);
        anim.enabled = true;
        bulletrb.isKinematic = true;
        IHitable VenumHitable = collision.gameObject.GetComponentInChildren<VenumDamageable>();
        INeedTarget NeedTarget = collision.gameObject.GetComponent<Bee>(); 
        VenumHitable?.GetHit(0);
        NeedTarget?.FocusAttack(ShootingBee);
    }

    public void DesroyBullet()
    {
        Destroy(this.gameObject);
    }
}
