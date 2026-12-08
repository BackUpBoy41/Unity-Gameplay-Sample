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
                player.Wind.SetWind(GetCurrentWindVelocity());
        }
    }

    private float GetCurrentWindVelocity()
    {
        return enableGusts && isGusting ? gustVelocity : windVelocity;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerScript enteringPlayer = other.GetComponentInParent<PlayerScript>();

        if (enteringPlayer == null)
            return;

        player = enteringPlayer;
        player.Wind.SetWind(GetCurrentWindVelocity());
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerScript exitingPlayer = other.GetComponentInParent<PlayerScript>();

        if (exitingPlayer != null && exitingPlayer == player)
        {
            player.Wind.ClearWind();
            player = null;
        }
    }
}