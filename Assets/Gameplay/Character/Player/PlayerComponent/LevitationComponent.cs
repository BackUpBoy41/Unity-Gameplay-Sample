using UnityEngine;

public class LevitationComponent : MonoBehaviour
{
    [SerializeField] private float minimumLightness = 3f;
    [SerializeField] private float runDurationRequired = 1.5f;
    [SerializeField] private float levitationDuration = 2f;
    [SerializeField] private float liftSpeed = 4f;
    [SerializeField] private float levitationGravity = 0.02f;
    [SerializeField] private float turnBoost = 2f;

    private float runTimer;
    private float levitationTimer;
    private bool hasBoosted;

    public bool IsLevitating { get; private set; }

    public float LevitationGravity => levitationGravity;

    public bool TryStartLevitation(float lightness, bool isRunning)
    {
        if (lightness < minimumLightness || !isRunning)
        {
            runTimer = 0f;
            return false;
        }

        runTimer += Time.deltaTime;

        if (runTimer < runDurationRequired)
            return false;

        runTimer = 0f;
        levitationTimer = levitationDuration;
        hasBoosted = false;
        IsLevitating = true;

        return true;
    }

    public float LiftSpeed => liftSpeed;

    public void UpdateLevitation()
    {
        if (!IsLevitating)
            return;

        levitationTimer -= Time.deltaTime;

        if (levitationTimer <= 0f)
            StopLevitation();
    }

    public float TryTurnBoost()
    {
        if (!IsLevitating || hasBoosted)
            return 0f;

        hasBoosted = true;
        return turnBoost;
    }

    public void StopLevitation()
    {
        IsLevitating = false;
        runTimer = 0f;
    }
}