using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowWithFixedOffset : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset;

    private void LateUpdate()
    {
        if (target == null) return;

        transform.position = target.position + offset;
        transform.rotation = Quaternion.identity;
    }
}
