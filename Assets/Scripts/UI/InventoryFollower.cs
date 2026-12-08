using UnityEngine;

public class InventoryFollower : MonoBehaviour
{
    [SerializeField] private PlayerScript player;
    [SerializeField] private Vector2 offset = new Vector2(10.3f, 7.6f);

    private void LateUpdate()
    {
        if (player == null) return;

        float direction = player.Anim.isFacingRight ? -1f : 1f;

        transform.position = player.transform.position
            + new Vector3(offset.x * direction, offset.y, 0f);
    }
}