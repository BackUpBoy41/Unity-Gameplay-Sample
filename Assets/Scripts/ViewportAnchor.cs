using UnityEngine;

public class ViewportAnchor : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private Vector2 anchor = new Vector2(0.1f, 0.9f);
    [SerializeField] private float distance = 10f;

    private void LateUpdate()
    {
        transform.position = targetCamera.ViewportToWorldPoint(
            new Vector3(anchor.x, anchor.y, distance)
        );
    }
}