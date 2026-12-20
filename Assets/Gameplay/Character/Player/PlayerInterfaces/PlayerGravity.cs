using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGravity : ICustomGravity
{
    private PlayerScript player;

    private float overrideMultiplier;
    private float overrideWeight;
    private float releaseDuration;
    private bool isOverridden;

    public PlayerGravity(PlayerScript player)
    {
        this.player = player;
    }

    public void SetGravity()
    {
        float effectiveMultiplier = Mathf.Lerp(
            player.Data.GravMultiplier,
            overrideMultiplier,
            overrideWeight);

        Vector2 newGravity = new Vector2(
            0, (-2 * player.Data.JumpForce) / 1);

        player.Movement.RB.gravityScale =
            (newGravity.y / Physics2D.gravity.y) * effectiveMultiplier;
    }

    public void SetGravMultiplier(float newGrav)
    {
        player.Data.GravMultiplier = newGrav;
    }

    public void OverrideGravity(float multiplier)
    {
        overrideMultiplier = multiplier;
        overrideWeight = 1f;
        isOverridden = true;

        SetGravity();
    }

    public void ReleaseGravityOverride(float duration)
    {
        isOverridden = false;
        releaseDuration = Mathf.Max(0.01f, duration);
    }

    public void UpdateGravityOverride()
    {
        if (isOverridden)
        {
            SetGravity();
            return;
        }

        if (overrideWeight <= 0f)
            return;

        overrideWeight = Mathf.MoveTowards(
            overrideWeight,
            0f,
            Time.fixedDeltaTime / releaseDuration);

        SetGravity();
    }
}