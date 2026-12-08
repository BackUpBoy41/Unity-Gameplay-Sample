using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetInShootRangeChecker : MonoBehaviour
{
    [SerializeField] private BeeRadarComponent Radar;
    [SerializeField] private Collider2D ShootingRangeCollider;

    public bool IsTargetInShootRange(Rigidbody2D target)
    {
        if (target == null) return false;

        // Vérifie si le point est dans le collider
        return ShootingRangeCollider.OverlapPoint(target.transform.position);
    }
}
