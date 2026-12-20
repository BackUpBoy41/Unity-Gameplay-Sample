using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private Rigidbody2D target;
    [SerializeField] public Bee bee;
    [SerializeField] private float bulletSpeed = 500f;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private bool shouldBulletCrash;

  
    public void Initialize(Bee bee)
    {   this.bee = bee;
        shouldBulletCrash = false;
        target = bee.currentTarget;
        
    }
    private void Update()
    {
        LeadBulletToTarget();
    }

    private void LeadBulletToTarget()
    {
        if (target != null && !shouldBulletCrash)
        {
            Vector2 moveDirection = (target.transform.position - transform.position).normalized * bulletSpeed;
            rb.velocity = moveDirection;
            StartCoroutine(SetBulletFollowingTargetLimit());
        }
    }
    private IEnumerator SetBulletFollowingTargetLimit()
    {
        yield return new WaitForSeconds(0.25f);
        shouldBulletCrash = true;
    }
}
