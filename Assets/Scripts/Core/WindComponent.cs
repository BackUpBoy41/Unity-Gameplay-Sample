using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindComponent : MonoBehaviour
{
    [SerializeField] private float windAcceleration = 20f;
    [SerializeField] private float windDeceleration = 40f;
    [SerializeField] private float airborneWindMultiplier = 1.25f;

    public float AirborneWindMultiplier => airborneWindMultiplier;
    [Header("Debug")]
    [SerializeField] private float windVelocity;
    [SerializeField] private float targetWindVelocity;

    public float WindVelocity => windVelocity;
    [SerializeField] private float gustAcceleration = 80f;

    private void FixedUpdate()
    {
        float acceleration = windAcceleration;

        if (targetWindVelocity == 0f)
        {
            acceleration = windDeceleration;
        }
        else if (Mathf.Abs(targetWindVelocity) > 20f || Mathf.Abs(windVelocity) > 20f)
        {
            acceleration = gustAcceleration;
        }

        windVelocity = Mathf.MoveTowards(
            windVelocity,
            targetWindVelocity,
            acceleration * Time.fixedDeltaTime);
    }

    public void SetWind(float velocity)
    {
        targetWindVelocity = velocity;
    }

    public void ClearWind()
    {
        targetWindVelocity = 0f;
    }

    public float GetModifiedVelocity(
        float movementVelocity, float multiplier)
    {
        return movementVelocity + windVelocity * multiplier;
    }
}