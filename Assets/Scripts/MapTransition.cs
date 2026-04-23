using UnityEngine;
using Unity.Cinemachine;

public class MapTransition : MonoBehaviour
{
    [Header("Teleport Settings")]
    [SerializeField] Transform playerWaypoint;      // Where the player appears
    [SerializeField] Vector2 playerOffset;          // X/Y offset from waypoint

    [Header("Camera Settings")]
    [SerializeField] PolygonCollider2D cameraBounds; // New confiner bounds

    CinemachineConfiner2D confiner;

    private void Awake()
    {
        confiner = FindObjectOfType<CinemachineConfiner2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        TeleportPlayer(collision.transform);
        UpdateCameraBounds();
    }

    private void TeleportPlayer(Transform player)
    {
        Vector3 targetPosition =
            playerWaypoint.position +
            new Vector3(playerOffset.x, playerOffset.y, 0f);

        player.position = targetPosition;
    }

    private void UpdateCameraBounds()
    {
        if (cameraBounds == null) return;

        confiner.BoundingShape2D = cameraBounds;
        confiner.InvalidateCache();
    }
}
