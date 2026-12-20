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

    [Header("Particles")]
    [SerializeField] private ParticleSystem snowParticles;
    [SerializeField] private float normalParticleSpeed = -45f;
    [SerializeField] private float gustParticleSpeed = -65f;
    [SerializeField] private float particleAcceleration = 20f;

    [Header("Blizzard")]
    [SerializeField] private BlizzardController blizzardController;

    private float currentParticleSpeed = -45f;

    private PlayerScript player;

    private void Update()
    {
        UpdateParticles();

        if (!enableGusts || player == null)
            return;

        timer += Time.deltaTime;

        float duration = isGusting
            ? gustDuration
            : normalDuration;

        if (timer >= duration)
        {
            timer = 0f;
            isGusting = !isGusting;

            ApplyWind();
        }
    }

    private Vector2 GetCurrentWindVelocity()
    {
        float velocity = enableGusts && isGusting
            ? gustVelocity
            : windVelocity;

        return (Vector2)transform.right * velocity;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        //Debug.Log("WindZone : entrée de " + other.name);

        PlayerScript enteringPlayer =
            other.GetComponentInParent<PlayerScript>();

        Debug.Log("Player détecté : " + enteringPlayer);
        Debug.Log("BlizzardController : " + blizzardController);

        if (enteringPlayer == null || enteringPlayer == player)
            return;

        player = enteringPlayer;

        timer = 0f;
        isGusting = false;

        if (blizzardController != null)
            blizzardController.StartFollowing();

        ApplyWind();

        if (overrideGravity)
        {
            player.Movement.gravity.OverrideGravity(
                gravityMultiplier
            );
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerScript exitingPlayer =
            other.GetComponentInParent<PlayerScript>();

        if (exitingPlayer != null && exitingPlayer == player)
        {
            player.Wind.ClearWind();

            if (overrideGravity)
            {
                player.Movement.gravity.ReleaseGravityOverride(
                    gravityRecoveryDuration
                );
            }

            if (blizzardController != null)
                blizzardController.StopFollowing();

            timer = 0f;
            isGusting = false;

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

        player.Wind.SetWind(
            GetCurrentWindVelocity(),
            overrideGravity,
            surfaceY
        );
    }

    private void UpdateParticles()
    {
        if (snowParticles == null)
            return;

        float targetSpeed = isGusting
            ? gustParticleSpeed
            : normalParticleSpeed;

        currentParticleSpeed = Mathf.MoveTowards(
            currentParticleSpeed,
            targetSpeed,
            particleAcceleration * Time.deltaTime
        );

        var velocity = snowParticles.velocityOverLifetime;
        velocity.x = currentParticleSpeed;
    }
}