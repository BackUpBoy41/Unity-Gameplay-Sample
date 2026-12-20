using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetInRangeChecker : MonoBehaviour
{
    [SerializeField] private BeeRadarComponent Radar;
    [SerializeField] private Collider2D RangeCollider;
    public bool IsTargetInRange(Rigidbody2D target)
    {
        if (target == null) return false;

        // Vérifie si le point est dans le collider
        return RangeCollider.OverlapPoint(target.transform.position);
    }
}
