using UnityEngine;

public class SectionTransition : MonoBehaviour
{
    [SerializeField] private CameraController2D cameraController;
    [SerializeField] private BoxCollider2D nextSectionBounds;
    [SerializeField] private float duration = 0.7f;
    [SerializeField] private Transform nextRoomRespawnPoint;
    [SerializeField] private bool teleportToRespawn = false;
    private bool used;

    void Awake()
    {
        if (cameraController == null || nextSectionBounds != cameraController.LevelBounds)
        {
            SetNextDeathZonesEnabled(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!used && !other.isTrigger && other.TryGetComponent<PlayerMovement>(out _))
        {
            used = true;
            SetNextDeathZonesEnabled(true);
            if (nextRoomRespawnPoint != null && other.TryGetComponent<PlayerHealth>(out PlayerHealth playerHealth))
            {
                playerHealth.SetRespawnPoint(nextRoomRespawnPoint.position);
            }
            if (teleportToRespawn && nextRoomRespawnPoint != null)
            {
                other.transform.position = nextRoomRespawnPoint.position;
                other.attachedRigidbody.linearVelocity = Vector2.zero;
            }
            cameraController.ChangeSection(nextSectionBounds, duration);
            gameObject.SetActive(false);
        }
    }

    void SetNextDeathZonesEnabled(bool state)
    {
        if (nextSectionBounds == null || nextSectionBounds.transform.parent == null)
        {
            return;
        }

        foreach (DeathZone zone in nextSectionBounds.transform.parent.GetComponentsInChildren<DeathZone>(true))
        {
            zone.enabled = state;
        }
    }
}
