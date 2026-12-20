using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindComponent : MonoBehaviour
{
    [Header("Wind Settings")]
    [SerializeField] private float windAcceleration = 20f;
    [SerializeField] private float windDeceleration = 40f;
    [SerializeField] private float airborneWindMultiplier = 1.25f;
    [SerializeField] private float gustAcceleration = 80f;


    private float waterSurfaceY;

    [Header("Debug")]
    [SerializeField] private Vector2 windVelocity;
    [SerializeField] private Vector2 targetWindVelocity;
    [SerializeField] private bool isInWater;

    public float AirborneWindMultiplier => airborneWindMultiplier;
    public float WindVelocity => windVelocity.x;

    private PlayerScript player;

    private void Awake()
    {
        player = GetComponentInParent<PlayerScript>();
    }

    private void FixedUpdate()
    {
        player.Movement.gravity.UpdateGravityOverride();

        if (isInWater)
        {
            windVelocity = targetWindVelocity;
            ApplyWaterMovement();
            return;
        }

        float acceleration = windAcceleration;

        if (targetWindVelocity == Vector2.zero)
        {
            acceleration = windDeceleration;
        }
        else if (targetWindVelocity.magnitude > 20f || windVelocity.magnitude > 20f)
        {
            acceleration = gustAcceleration;
        }

        windVelocity = Vector2.MoveTowards(
            windVelocity,
            targetWindVelocity,
            acceleration * Time.fixedDeltaTime);

        ApplyVerticalWind();
    }

    private void ApplyVerticalWind()
    {
        if (Mathf.Abs(windVelocity.y) < 0.001f)
            return;

        if (!player.Movement.CanSetVelocity)
            return;

        Rigidbody2D rb = player.Movement.RB;

        rb.AddForce(
            Vector2.up * windVelocity.y * player.Weight.WindMultiplier * rb.mass,
            ForceMode2D.Force);
    }

    private void ApplyWaterMovement()
    {
        if (!player.Movement.CanSetVelocity)
            return;

        Rigidbody2D rb = player.Movement.RB;

        if (rb.position.y >= waterSurfaceY)
            return;

        float multiplier = player.Weight.WindMultiplier;

        float acceleration = Mathf.Abs(windVelocity.y) * multiplier;

        float gravity = Physics2D.gravity.y * rb.gravityScale;

        rb.AddForce(
            Vector2.up * (acceleration - gravity) * rb.mass,
            ForceMode2D.Force);
    }

    public void SetWind(Vector2 velocity, bool water = false, float surfaceY = 0f)
    {
        targetWindVelocity = velocity;
        isInWater = water;
        waterSurfaceY = surfaceY;
    }

    public void ClearWind()
    {
        targetWindVelocity = Vector2.zero;

        if (isInWater)
        {
            windVelocity.y = 0f;
        }

        isInWater = false;
    }

    public float GetModifiedVelocity(float movementVelocity, float multiplier)
    {
        return movementVelocity + windVelocity.x * multiplier;
    }

    public void ResetWind()
    {
        windVelocity = Vector2.zero;
        targetWindVelocity = Vector2.zero;
        isInWater = false;
        waterSurfaceY = 0f;
    }

}