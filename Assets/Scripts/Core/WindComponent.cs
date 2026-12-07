using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindComponent : MonoBehaviour
{
    [SerializeField] private float windAcceleration = 20f;
    [SerializeField] private float windDeceleration = 40f;
    [SerializeField] private float airborneWindMultiplier = 1.25f;

    public float AirborneWindMultiplier => airborneWindMultiplier;

    private float windVelocity;
    private float targetWindVelocity;

    public float WindVelocity => windVelocity;

    private void FixedUpdate()
    {
        float acceleration = targetWindVelocity == 0f
            ? windDeceleration
            : windAcceleration;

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