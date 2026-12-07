using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindZone : MonoBehaviour
{
    [SerializeField] private float windVelocity = -20f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerScript player =
            other.GetComponentInParent<PlayerScript>();

        if (player != null)
            player.Wind.SetWind(windVelocity);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerScript player =
            other.GetComponentInParent<PlayerScript>();

        if (player != null)
            player.Wind.ClearWind();
    }
}