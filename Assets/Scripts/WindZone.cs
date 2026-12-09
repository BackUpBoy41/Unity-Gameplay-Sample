using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindZone : MonoBehaviour
{
    [Header("Wind Settings")]
    [SerializeField] private float windVelocity = -20f;
    [SerializeField] private bool enableGusts = false;
    [SerializeField] private float gustVelocity = -60f;
    [SerializeField] private float normalDuration = 5f;
    [SerializeField] private float gustDuration = 3f;
    [Header("Gravity Override")]
    [SerializeField] private bool overrideGravity = false;
    [SerializeField] private float gravityMultiplier = 0.5f;
    [SerializeField] private float gravityRecoveryDuration = 0.5f;
    [Header("Debug")]
    [SerializeField] private float timer;
    [SerializeField] private bool isGusting;


    private PlayerScript player;

    private void Update()
    {
        if (!enableGusts)
            return;

        timer += Time.deltaTime;

        float duration = isGusting ? gustDuration : normalDuration;

        if (timer >= duration)
        {
            timer = 0f;
            isGusting = !isGusting;

            if (player != null)
            {
                ApplyWind();
            }
        }
    }

    private Vector2 GetCurrentWindVelocity()
    {
        float velocity = enableGusts && isGusting ? gustVelocity : windVelocity;

        return (Vector2)transform.right * velocity;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerScript enteringPlayer = other.GetComponentInParent<PlayerScript>();

        if (enteringPlayer == null)
            return;

        player = enteringPlayer; 
        ApplyWind();

        if (overrideGravity)
        {
            player.Movement.gravity.OverrideGravity(gravityMultiplier);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerScript exitingPlayer = other.GetComponentInParent<PlayerScript>();

        if (exitingPlayer != null && exitingPlayer == player)
        {
            player.Wind.ClearWind();

            if (overrideGravity)
            {
                player.Movement.gravity.ReleaseGravityOverride(gravityRecoveryDuration);
            }

            player = null;
        }
    }
    private void ApplyWind()
    {
        float surfaceY = 0f;

        if (overrideGravity)
        {
            surfaceY = GetComponent<Collider2D>().bounds.max.y;
        }

        player.Wind.SetWind(GetCurrentWindVelocity(), overrideGravity, surfaceY);
    }
}