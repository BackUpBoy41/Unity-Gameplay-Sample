using UnityEngine;

public class WeightComponent : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private float jumpWeightFactor = 0.1f;
    [SerializeField] private float glideFactor = 0.15f;

    public float GlideMultiplier =>
        Mathf.Clamp(1f - Lightness * glideFactor, 0.05f, 1f);

    [SerializeField] private float maxFallSpeed = 50f;
    [SerializeField] private float minGlideSpeed = 3f;

    public float MaxFallSpeed => maxFallSpeed;

    public float GlideFallSpeed => Mathf.Lerp(minGlideSpeed, maxFallSpeed, GlideMultiplier);

    [SerializeField] private float heavyGravityFactor = 0.25f;

    public float GravityMultiplier => 1f + Heaviness * heavyGravityFactor;
    [SerializeField] private float windResistanceFactor = 0.25f;
    [SerializeField] private float windSensitivityFactor = 0.15f;

    public float WindMultiplier => Mathf.Max(0f, 1f + Lightness * windSensitivityFactor - Heaviness * windResistanceFactor);

    [SerializeField] private float minimumAnchoringWeight = 3f;

    public bool CanAnchor => Heaviness >= minimumAnchoringWeight;

    public float CrouchWindMultiplier => CanAnchor ? 0f : WindMultiplier;

    public float TotalWeight
    {
        get
        {
            float weight = 0f;

            foreach (var slot in inventory.Slots)
            {
                if (slot.currentSlotItem == null)
                    continue;

                Item item = slot.currentSlotItem.GetComponent<Item>();

                if (item != null && item.Data != null)
                    weight += item.Data.Weight;
            }

            return weight;
        }
    }
    [SerializeField] private float debugTotalWeight;

    private void Update()
    {
        debugTotalWeight = TotalWeight;
    }

    public float Lightness => Mathf.Max(0f, -TotalWeight);

    public float Heaviness => Mathf.Max(0f, TotalWeight);

    public float JumpMultiplier =>
        Mathf.Clamp(1f - TotalWeight * jumpWeightFactor, 0.5f, 1.5f);
}